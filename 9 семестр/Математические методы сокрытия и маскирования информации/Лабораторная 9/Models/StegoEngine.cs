using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Лабораторная_9.Models;

internal static class StegoEngine
{
    public static byte[] BuildPayload(byte[] messageBytes, int maxBitCapacity)
    {
        long totalBits = 32L + messageBytes.Length * 8L;
        if (totalBits > maxBitCapacity)
            throw new ArgumentException(
                $"Сообщение слишком велико: нужно {totalBits} бит, доступно {maxBitCapacity} бит.");

        byte[] lenPrefix = BitConverter.GetBytes(messageBytes.Length * 8);
        byte[] payload = new byte[4 + messageBytes.Length];
        Buffer.BlockCopy(lenPrefix, 0, payload, 0, 4);
        Buffer.BlockCopy(messageBytes, 0, payload, 4, messageBytes.Length);
        return payload;
    }

    public static byte[] GenerateRandomMessage(int byteCount, int seed)
    {
        var rng = new Random(seed);
        byte[] msg = new byte[Math.Max(1, byteCount)];
        rng.NextBytes(msg);
        return msg;
    }

    public static byte[] ReadMessageFromFileOrText(
        string? inputPath,
        string? text,
        int fallbackRandomBytes,
        int seed)
    {
        if (!string.IsNullOrWhiteSpace(inputPath))
            return File.ReadAllBytes(inputPath);

        if (text != null)
            return Encoding.UTF8.GetBytes(text);

        return GenerateRandomMessage(fallbackRandomBytes, seed);
    }

    private static int GetBit(byte[] data, int bitIndex) =>
        (data[bitIndex >> 3] >> (bitIndex & 7)) & 1;

    private static byte AdjustByteLsbM(byte current, int targetBit, Random rng)
    {
        if ((current & 1) == targetBit)
            return current;

        if (current == 0)
            return 1;
        if (current == 255)
            return 254;

        return (byte)(current + (rng.Next(2) == 0 ? -1 : 1));
    }

    private static List<int> BuildShuffledPool(BmpContainer bmp, double rate, int seed)
    {
        if (rate <= 0.0 || rate > 1.0)
            throw new ArgumentOutOfRangeException(nameof(rate), "Рейт внедрения должен быть в диапазоне (0.0, 1.0].");

        List<int> allIndices = bmp.GetSampleByteIndices();
        int activePoolCount = Math.Max(1, (int)Math.Floor(allIndices.Count * rate));

        var rng = new Random(seed);
        var pool = new List<int>(activePoolCount);
        for (int i = 0; i < activePoolCount; i++)
            pool.Add(allIndices[i]);

        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        return pool;
    }

    public static void Embed(
        BmpContainer bmp,
        StegoMethod method,
        double rate,
        byte[] messageBytes,
        int seed,
        out int embeddedMessageBits,
        out int modifiedContainerBytes)
    {
        List<int> pool = BuildShuffledPool(bmp, rate, seed);
        var rng = new Random(seed);
        modifiedContainerBytes = 0;

        if (method == StegoMethod.LsbR || method == StegoMethod.LsbM)
        {
            byte[] payload = BuildPayload(messageBytes, pool.Count);
            int totalPayloadBits = payload.Length * 8;
            embeddedMessageBits = Math.Max(0, totalPayloadBits - 32);

            for (int i = 0; i < totalPayloadBits; i++)
            {
                int idx = pool[i];
                byte oldVal = bmp.RawBytes[idx];
                int bit = GetBit(payload, i);

                byte newVal = method == StegoMethod.LsbR
                    ? (byte)((oldVal & ~1) | bit)
                    : AdjustByteLsbM(oldVal, bit, rng);

                if (newVal != oldVal)
                {
                    bmp.RawBytes[idx] = newVal;
                    modifiedContainerBytes++;
                }
            }
        }
        else if (method == StegoMethod.Hamming74)
        {
            int maxBits = (pool.Count / 7) * 4;
            byte[] payload = BuildPayload(messageBytes, maxBits);
            int totalPayloadBits = payload.Length * 8;
            int paddedBits = ((totalPayloadBits + 3) / 4) * 4;
            embeddedMessageBits = Math.Max(0, totalPayloadBits - 32);

            int neededBlocks = paddedBits / 4;
            for (int b = 0; b < neededBlocks; b++)
            {
                int m0 = GetBit(payload, b * 4 + 0);
                int m1 = GetBit(payload, b * 4 + 1);
                int m2 = GetBit(payload, b * 4 + 2);
                int m3 = GetBit(payload, b * 4 + 3);

                int p1 = m0 ^ m1 ^ m3;
                int p2 = m0 ^ m2 ^ m3;
                int p4 = m1 ^ m2 ^ m3;

                int[] targetBits = { p1, p2, m0, p4, m1, m2, m3 };

                int syndrome = 0;
                int baseOffset = b * 7;
                for (int pos = 1; pos <= 7; pos++)
                {
                    int idx = pool[baseOffset + (pos - 1)];
                    int currentLsb = bmp.RawBytes[idx] & 1;
                    if (currentLsb != targetBits[pos - 1])
                        syndrome ^= pos;
                }

                if (syndrome is >= 1 and <= 7)
                {
                    int targetIdx = pool[baseOffset + (syndrome - 1)];
                    byte oldVal = bmp.RawBytes[targetIdx];
                    int newBit = targetBits[syndrome - 1];
                    byte newVal = AdjustByteLsbM(oldVal, newBit, rng);
                    if (newVal != oldVal)
                    {
                        bmp.RawBytes[targetIdx] = newVal;
                        modifiedContainerBytes++;
                    }
                }
            }
        }
        else
        {
            throw new ArgumentOutOfRangeException(nameof(method));
        }
    }

    public static byte[] Extract(BmpContainer bmp, StegoMethod method, double rate, int seed)
    {
        List<int> pool = BuildShuffledPool(bmp, rate, seed);
        var extractedBits = new List<int>();

        if (method == StegoMethod.LsbR || method == StegoMethod.LsbM)
        {
            for (int i = 0; i < pool.Count; i++)
                extractedBits.Add(bmp.RawBytes[pool[i]] & 1);
        }
        else if (method == StegoMethod.Hamming74)
        {
            int blocks = pool.Count / 7;
            for (int b = 0; b < blocks; b++)
            {
                int baseOffset = b * 7;
                int c1 = bmp.RawBytes[pool[baseOffset + 0]] & 1;
                int c2 = bmp.RawBytes[pool[baseOffset + 1]] & 1;
                int c3 = bmp.RawBytes[pool[baseOffset + 2]] & 1; // m0
                int c4 = bmp.RawBytes[pool[baseOffset + 3]] & 1;
                int c5 = bmp.RawBytes[pool[baseOffset + 4]] & 1; // m1
                int c6 = bmp.RawBytes[pool[baseOffset + 5]] & 1; // m2
                int c7 = bmp.RawBytes[pool[baseOffset + 6]] & 1; // m3

                int s1 = c1 ^ c3 ^ c5 ^ c7;
                int s2 = c2 ^ c3 ^ c6 ^ c7;
                int s4 = c4 ^ c5 ^ c6 ^ c7;
                int syndrome = (s4 << 2) | (s2 << 1) | s1;

                int m0 = c3;
                int m1 = c5;
                int m2 = c6;
                int m3 = c7;

                if (syndrome is >= 1 and <= 7)
                {
                    switch (syndrome - 1)
                    {
                        case 2: m0 ^= 1; break;
                        case 4: m1 ^= 1; break;
                        case 5: m2 ^= 1; break;
                        case 6: m3 ^= 1; break;
                    }
                }

                extractedBits.Add(m0);
                extractedBits.Add(m1);
                extractedBits.Add(m2);
                extractedBits.Add(m3);
            }
        }

        if (extractedBits.Count < 32)
            throw new InvalidDataException("Недостаточно бит для чтения заголовка длины.");

        byte[] lenBytes = new byte[4];
        for (int b = 0; b < 4; b++)
        {
            int val = 0;
            for (int bit = 0; bit < 8; bit++)
                val |= extractedBits[b * 8 + bit] << bit;
            lenBytes[b] = (byte)val;
        }

        int msgBitsCount = BitConverter.ToInt32(lenBytes, 0);
        if (msgBitsCount < 0 || msgBitsCount % 8 != 0 || 32L + msgBitsCount > extractedBits.Count)
            throw new InvalidDataException($"Некорректная длина сообщения ({msgBitsCount} бит).");

        int msgByteCount = msgBitsCount / 8;
        byte[] result = new byte[msgByteCount];
        for (int i = 0; i < msgByteCount; i++)
        {
            int val = 0;
            for (int bit = 0; bit < 8; bit++)
                val |= extractedBits[32 + i * 8 + bit] << bit;
            result[i] = (byte)val;
        }

        return result;
    }

    public static double ComputePsnr(BmpContainer original, BmpContainer stego)
    {
        List<int> indices = original.GetSampleByteIndices();
        double mse = 0.0;
        for (int i = 0; i < indices.Count; i++)
        {
            int idx = indices[i];
            double diff = original.RawBytes[idx] - stego.RawBytes[idx];
            mse += diff * diff;
        }
        mse /= indices.Count;
        if (mse == 0.0) return double.PositiveInfinity;
        return 10.0 * Math.Log10((255.0 * 255.0) / mse);
    }
}