using System;
using System.Collections.Generic;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace Лабораторная_работа_2
{
    internal sealed record PrimeGenerationResult(BigInteger Prime, long Iterations);

    internal class CryptoMath
    {
        private static readonly int[] SmallPrimesUnder2000 = GeneratePrimesUpTo(2000);

        public static PrimeGenerationResult GeneratePrimeWithStats(int bits, int rounds)
        {
            if (bits < 2)
                throw new ArgumentOutOfRangeException(nameof(bits), "Количество бит должно быть >= 2.");
            if (rounds < 1)
                throw new ArgumentOutOfRangeException(nameof(rounds), "Число проверок должно быть >= 1.");

            if (bits == 2)
                return new PrimeGenerationResult(3, 1);

            long iterations = 0;

            while (true)
            {
                iterations++;
                BigInteger candidate = GenerateRandomOddWithMsbSet(bits);

                if (!PassesSmallPrimesDivisibility(candidate))
                    continue;

                if (IsProbablePrime(candidate, rounds))
                    return new PrimeGenerationResult(candidate, iterations);
            }
        }

        private static BigInteger GenerateRandomOddWithMsbSet(int bits)
        {
            int byteCount = (bits + 7) / 8;
            byte[] bytes = new byte[byteCount + 1]; // +1 байт со знаком 0, чтобы BigInteger всегда был положительным
            RandomNumberGenerator.Fill(bytes.AsSpan(0, byteCount));

            // Очищаем лишние биты в старшем значимом байте
            int excessBits = byteCount * 8 - bits;
            if (excessBits > 0)
            {
                int mask = 0xFF >> excessBits;
                bytes[byteCount - 1] &= (byte)mask;
            }

            // Устанавливаем старший бит (гарантия длины ровно bits бит)
            int msbIndexInByte = (bits - 1) % 8;
            bytes[byteCount - 1] |= (byte)(1 << msbIndexInByte);

            // Устанавливаем младший бит (гарантия нечётности)
            bytes[0] |= 1;

            bytes[byteCount] = 0;
            return new BigInteger(bytes);
        }

        private static bool PassesSmallPrimesDivisibility(BigInteger candidate)
        {
            foreach (int p in SmallPrimesUnder2000)
            {
                if (candidate == p)
                    return true;
                if (candidate % p == 0)
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Вероятностный тест простоты Рабина — Миллера.
        /// Представляет p - 1 = 2^b * m, где m нечётно.
        /// </summary>
        public static bool IsProbablePrime(BigInteger n, int rounds)
        {
            if (n < 2)
                return false;
            if (n == 2 || n == 3)
                return true;
            if (n.IsEven)
                return false;

            foreach (int p in SmallPrimesUnder2000)
            {
                if (n == p)
                    return true;
                if (n % p == 0)
                    return false;
            }

            // Разложение n - 1 = 2^b * m
            BigInteger d = n - 1;
            int b = 0;
            while (d.IsEven)
            {
                d >>= 1;
                b++;
            }
            BigInteger m = d;

            BigInteger nMinusOne = n - 1;

            for (int r = 0; r < rounds; r++)
            {
                BigInteger a = RandomInRange(2, n - 2);
                BigInteger z = BigInteger.ModPow(a, m, n);

                if (z == 1 || z == nMinusOne)
                    continue;

                bool composite = true;
                for (int j = 1; j < b; j++)
                {
                    z = BigInteger.ModPow(z, 2, n);
                    if (z == 1)
                        return false;
                    if (z == nMinusOne)
                    {
                        composite = false;
                        break;
                    }
                }

                if (composite)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Возвращает список первообразных корней по модулю n (до limit элементов).
        /// Первообразные корни по модулю n существуют тогда и только тогда,
        /// когда n равно 2, 4, p^k или 2*p^k для нечётного простого p и k >= 1.
        /// </summary>
        public static List<BigInteger> FindPrimitiveRoots(BigInteger n, int limit)
        {
            var result = new List<BigInteger>();
            if (n < 2 || limit <= 0)
                return result;

            if (!HasPrimitiveRoot(n))
                return result;

            BigInteger phi = EulerPhi(n);
            List<BigInteger> primeFactorsOfPhi = DistinctPrimeFactors(phi);

            for (BigInteger a = 1; a < n; a++)
            {
                if (BigInteger.GreatestCommonDivisor(a, n) != 1)
                    continue;

                bool isPrimitiveRoot = true;
                foreach (BigInteger q in primeFactorsOfPhi)
                {
                    BigInteger exponent = phi / q;
                    if (BigInteger.ModPow(a, exponent, n) == 1)
                    {
                        isPrimitiveRoot = false;
                        break;
                    }
                }

                if (isPrimitiveRoot)
                {
                    result.Add(a);
                    if (result.Count >= limit)
                        break;
                }
            }

            return result;
        }

        /// <summary>
        /// Быстрый поиск первого первообразного корня для простого модуля p.
        /// </summary>
        public static BigInteger FindFirstPrimitiveRootForPrime(BigInteger p)
        {
            if (p < 2)
                return -1;
            if (p == 2)
                return 1;

            BigInteger phi = p - 1;
            List<BigInteger> primeFactorsOfPhi = DistinctPrimeFactors(phi);

            for (BigInteger a = 2; a < p; a++)
            {
                bool ok = true;
                foreach (BigInteger q in primeFactorsOfPhi)
                {
                    if (BigInteger.ModPow(a, phi / q, p) == 1)
                    {
                        ok = false;
                        break;
                    }
                }

                if (ok)
                    return a;
            }

            return -1;
        }

        private static bool HasPrimitiveRoot(BigInteger n)
        {
            if (n == 2 || n == 4)
                return true;

            // Проверяем n = p^k (p нечётное простое)
            if (IsPrimePower(n, out BigInteger basePrime, out int exponent) && basePrime > 2 && exponent >= 1)
                return true;

            // Проверяем n = 2 * p^k (p нечётное простое)
            if (n.IsEven)
            {
                BigInteger half = n >> 1;
                if (!half.IsEven && IsPrimePower(half, out basePrime, out exponent) && basePrime > 2 && exponent >= 1)
                    return true;
            }

            return false;
        }

        private static bool IsPrimePower(BigInteger value, out BigInteger primeBase, out int exponent)
        {
            primeBase = 0;
            exponent = 0;

            if (value < 2)
                return false;

            if (IsProbablePrime(value, 12))
            {
                primeBase = value;
                exponent = 1;
                return true;
            }

            int maxExp = (int)value.GetBitLength();
            for (int k = 2; k <= maxExp; k++)
            {
                BigInteger root = IntegerNthRoot(value, k);
                if (root >= 2 && BigInteger.Pow(root, k) == value && IsProbablePrime(root, 12))
                {
                    primeBase = root;
                    exponent = k;
                    return true;
                }
            }

            return false;
        }

        private static BigInteger IntegerNthRoot(BigInteger value, int n)
        {
            if (value == 0 || value == 1)
                return value;

            BigInteger low = 1;
            BigInteger high = BigInteger.One << (((int)value.GetBitLength() + n - 1) / n + 1);

            while (low <= high)
            {
                BigInteger mid = (low + high) >> 1;
                BigInteger pow = BigInteger.Pow(mid, n);
                if (pow == value)
                    return mid;
                if (pow < value)
                    low = mid + 1;
                else
                    high = mid - 1;
            }

            return high;
        }

        private static BigInteger EulerPhi(BigInteger n)
        {
            BigInteger result = n;
            BigInteger temp = n;

            foreach (int p in SmallPrimesUnder2000)
            {
                if ((BigInteger)p * p > temp)
                    break;

                if (temp % p == 0)
                {
                    while (temp % p == 0)
                        temp /= p;
                    result -= result / p;
                }
            }

            if (temp > 1)
            {
                // Для больших остатков используем разложение Полларда (rho)
                foreach (BigInteger factor in FactorizeLarge(temp))
                {
                    if (result % factor == 0)
                        result -= result / factor;
                }
            }

            return result;
        }

        private static List<BigInteger> DistinctPrimeFactors(BigInteger n)
        {
            var factors = new HashSet<BigInteger>();
            BigInteger temp = n;

            foreach (int p in SmallPrimesUnder2000)
            {
                if ((BigInteger)p * p > temp)
                    break;

                if (temp % p == 0)
                {
                    factors.Add(p);
                    while (temp % p == 0)
                        temp /= p;
                }
            }

            if (temp > 1)
            {
                foreach (BigInteger f in FactorizeLarge(temp))
                    factors.Add(f);
            }

            return factors.OrderBy(x => x).ToList();
        }

        private static IEnumerable<BigInteger> FactorizeLarge(BigInteger n)
        {
            if (n <= 1)
                yield break;

            if (IsProbablePrime(n, 15))
            {
                yield return n;
                yield break;
            }

            BigInteger divisor = PollardRho(n);
            foreach (BigInteger f in FactorizeLarge(divisor))
                yield return f;
            foreach (BigInteger f in FactorizeLarge(n / divisor))
                yield return f;
        }

        private static BigInteger PollardRho(BigInteger n)
        {
            if (n.IsEven)
                return 2;

            while (true)
            {
                BigInteger c = RandomInRange(1, n - 1);
                BigInteger x = RandomInRange(2, n - 1);
                BigInteger y = x;
                BigInteger d = 1;

                while (d == 1)
                {
                    x = (BigInteger.ModPow(x, 2, n) + c) % n;
                    y = (BigInteger.ModPow(y, 2, n) + c) % n;
                    y = (BigInteger.ModPow(y, 2, n) + c) % n;
                    d = BigInteger.GreatestCommonDivisor(BigInteger.Abs(x - y), n);
                }

                if (d < n)
                    return d;
            }
        }

        private static BigInteger RandomInRange(BigInteger minInclusive, BigInteger maxInclusive)
        {
            if (minInclusive > maxInclusive)
                throw new ArgumentException("minInclusive не может быть больше maxInclusive.");
            if (minInclusive == maxInclusive)
                return minInclusive;

            BigInteger span = maxInclusive - minInclusive + 1;
            int byteCount = span.ToByteArray(isUnsigned: true).Length;
            byte[] bytes = new byte[byteCount + 1];

            while (true)
            {
                RandomNumberGenerator.Fill(bytes.AsSpan(0, byteCount));
                bytes[byteCount] = 0;
                BigInteger value = new BigInteger(bytes);
                if (value < span)
                    return minInclusive + value;
            }
        }

        private static int[] GeneratePrimesUpTo(int max)
        {
            bool[] isComposite = new bool[max + 1];
            for (int i = 2; i * i <= max; i++)
            {
                if (!isComposite[i])
                {
                    for (int j = i * i; j <= max; j += i)
                        isComposite[j] = true;
                }
            }

            var list = new List<int>();
            for (int i = 2; i <= max; i++)
            {
                if (!isComposite[i])
                    list.Add(i);
            }
            return list.ToArray();
        }
    }
}
