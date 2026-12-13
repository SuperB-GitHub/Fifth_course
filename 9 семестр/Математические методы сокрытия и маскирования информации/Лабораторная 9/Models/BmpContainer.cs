using System;
using System.Collections.Generic;
using System.IO;

namespace Лабораторная_9.Models;

internal sealed class BmpContainer
{
    public byte[] RawBytes { get; }
    public int PixelDataOffset { get; }
    public int Width { get; }
    public int Height { get; }
    public short BitsPerPixel { get; }
    public int Stride { get; }

    private BmpContainer(
        byte[] rawBytes,
        int pixelDataOffset,
        int width,
        int height,
        short bitsPerPixel,
        int stride)
    {
        RawBytes = rawBytes;
        PixelDataOffset = pixelDataOffset;
        Width = width;
        Height = height;
        BitsPerPixel = bitsPerPixel;
        Stride = stride;
    }

    public static BmpContainer Load(string path)
    {
        byte[] data = File.ReadAllBytes(path);
        if (data.Length < 54 || data[0] != (byte)'B' || data[1] != (byte)'M')
            throw new InvalidDataException("Файл не является корректным BMP.");

        int dataOffset = BitConverter.ToInt32(data, 10);
        int width = BitConverter.ToInt32(data, 18);
        int height = BitConverter.ToInt32(data, 22);
        short bpp = BitConverter.ToInt16(data, 28);
        int compression = BitConverter.ToInt32(data, 30);

        if (bpp != 24 || compression != 0)
            throw new NotSupportedException(
                $"Поддерживаются только несжатые 24-битные BMP (получено bpp={bpp}, compression={compression}).");

        int absHeight = Math.Abs(height);
        int stride = ((width * 3 + 3) / 4) * 4;
        if (dataOffset + stride * absHeight > data.Length)
            throw new InvalidDataException("Размер пиксельных данных BMP меньше ожидаемого.");

        return new BmpContainer(data, dataOffset, width, absHeight, bpp, stride);
    }

    /// <summary>
    /// Возвращает индексы байтов активных пиксельных каналов (без байтов выравнивания строк).
    /// </summary>
    public List<int> GetSampleByteIndices()
    {
        int rowActiveBytes = Width * 3;
        var indices = new List<int>(Height * rowActiveBytes);

        for (int y = 0; y < Height; y++)
        {
            int rowStart = PixelDataOffset + y * Stride;
            for (int x = 0; x < rowActiveBytes; x++)
            {
                indices.Add(rowStart + x);
            }
        }

        return indices;
    }
}