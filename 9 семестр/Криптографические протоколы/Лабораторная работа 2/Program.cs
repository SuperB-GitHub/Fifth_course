using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace Лабораторная_работа_2
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=================================================================");
                Console.WriteLine(" ЛАБОРАТОРНАЯ РАБОТА: ОБМЕН КЛЮЧАМИ ПО СХЕМЕ ДИФФИ — ХЕЛЛМАНА");
                Console.WriteLine("=================================================================");
                Console.WriteLine("1. Сгенерировать n-битное простое число (тест Рабина — Миллера)");
                Console.WriteLine("2. Найти все простые числа в заданном диапазоне [L; R]");
                Console.WriteLine("3. Найти первые 100 первообразных корней по модулю n");
                Console.WriteLine("4. Моделировать обмен ключами по схеме Диффи — Хеллмана");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт меню: ");

                string? choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        RunGeneratePrimeByBits();
                        break;
                    case "2":
                        RunPrimesInRange();
                        break;
                    case "3":
                        RunFirst100PrimitiveRoots();
                        break;
                    case "4":
                        RunDiffieHellman();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный пункт меню. Попробуйте снова.");
                        break;
                }
            }
        }

        // ПУНКТЫ МЕНЮ
        static void RunGeneratePrimeByBits()
        {
            int bits = ReadInt("Введите количество бит n (например, 65 или 128): ", min: 2, max: 4096);
            int rounds = ReadInt("Введите количество проверок t в тесте Рабина — Миллера (например, 10): ", min: 1, max: 200);

            var sw = Stopwatch.StartNew();
            var result = CryptoMath.GeneratePrimeWithStats(bits, rounds);
            sw.Stop();

            Console.WriteLine();
            Console.WriteLine($"Сгенерированное простое число ({bits} бит): {result.Prime}");
            Console.WriteLine($"Количество итераций генерации: {result.Iterations}");
            Console.WriteLine($"Затраченное время: {FormatElapsed(sw.Elapsed)}");
        }

        static void RunPrimesInRange()
        {
            BigInteger start = ReadBigInteger("Введите левую границу диапазона (целое число): ");
            BigInteger end = ReadBigInteger("Введите правую границу диапазона (целое число): ");

            if (start > end)
            {
                (start, end) = (end, start);
                Console.WriteLine($"Границы поменяны местами: [{start}; {end}]");
            }

            var sw = Stopwatch.StartNew();
            var primes = new List<BigInteger>();

            BigInteger current = start < 2 ? 2 : start;
            if (current == 2 && end >= 2)
            {
                primes.Add(2);
                current = 3;
            }
            else if (current.IsEven)
            {
                current += 1;
            }

            for (; current <= end; current += 2)
            {
                if (CryptoMath.IsProbablePrime(current, rounds: 10))
                {
                    primes.Add(current);
                }
            }

            sw.Stop();

            Console.WriteLine();
            Console.WriteLine($"Найдено простых чисел в диапазоне [{start}; {end}]: {primes.Count}");
            Console.WriteLine($"Затраченное время: {FormatElapsed(sw.Elapsed)}");

            if (primes.Count > 0)
            {
                Console.WriteLine("Список простых чисел:");
                Console.WriteLine(string.Join(", ", primes));
            }
        }

        static void RunFirst100PrimitiveRoots()
        {
            BigInteger modulus = ReadBigInteger("Введите модуль n (целое число >= 2): ");

            if (modulus < 2)
            {
                Console.WriteLine("Модуль n должен быть не меньше 2.");
                return;
            }

            var sw = Stopwatch.StartNew();
            List<BigInteger> roots = CryptoMath.FindPrimitiveRoots(modulus, limit: 100);
            sw.Stop();

            Console.WriteLine();
            Console.WriteLine($"Затраченное время поиска: {FormatElapsed(sw.Elapsed)}");

            if (roots.Count == 0)
            {
                Console.WriteLine($"Для модуля n = {modulus} первообразные корни не существуют (существуют только для n = 2, 4, p^a, 2*p^a, где p — нечётное простое).");
                return;
            }

            Console.WriteLine($"Найдено первообразных корней: {roots.Count} (запрошено до 100)");
            Console.WriteLine(string.Join(", ", roots));
        }

        static void RunDiffieHellman()
        {
            Console.WriteLine("Выберите режим задания параметров n, X_A, X_B:");
            Console.WriteLine("1 — Сгенерировать большие простые числа автоматически (> 2^64)");
            Console.WriteLine("2 — Ввести значения n, X_A, X_B вручную (или часть сгенерировать)");
            Console.Write("Ваш выбор: ");
            string? mode = Console.ReadLine()?.Trim();

            BigInteger n;
            BigInteger xa;
            BigInteger xb;

            if (mode == "2")
            {
                n = ReadOptionalGeneratedPrime("Введите простое число n (или 'g' для генерации простого > 2^64): ", defaultBits: 72);
                xa = ReadOptionalGeneratedPrime("Введите секретное число X_A (или 'g' для генерации простого > 2^64): ", defaultBits: 68);
                xb = ReadOptionalGeneratedPrime("Введите секретное число X_B (или 'g' для генерации простого > 2^64): ", defaultBits: 68);
            }
            else
            {
                int nBits = ReadInt("Введите битность простого модуля n (рекомендуется >= 65 для числа > 2^64, по умолчанию 72): ", min: 8, max: 1024, allowEmpty: true, defaultValue: 72);
                int xBits = ReadInt("Введите битность секретных чисел X_A и X_B (по умолчанию 68): ", min: 4, max: 1024, allowEmpty: true, defaultValue: 68);

                var genSw = Stopwatch.StartNew();
                n = CryptoMath.GeneratePrimeWithStats(nBits, rounds: 12).Prime;
                xa = CryptoMath.GeneratePrimeWithStats(xBits, rounds: 12).Prime;
                xb = CryptoMath.GeneratePrimeWithStats(xBits, rounds: 12).Prime;
                genSw.Stop();

                Console.WriteLine($"Сгенерированы простые числа за {FormatElapsed(genSw.Elapsed)}.");
            }

            if (n < 3)
            {
                Console.WriteLine("Модуль n должен быть простым числом >= 3.");
                return;
            }

            if (!CryptoMath.IsProbablePrime(n, rounds: 12))
            {
                Console.WriteLine("Внимание: введённое число n не прошло проверку на простоту (тест Рабина — Миллера).");
            }

            var rootSw = Stopwatch.StartNew();
            BigInteger g = CryptoMath.FindFirstPrimitiveRootForPrime(n);
            rootSw.Stop();

            if (g < 0)
            {
                Console.WriteLine($"Не удалось найти первообразный корень по модулю n = {n}.");
                return;
            }

            // Абонент A: Y_A = g^X_A mod n
            BigInteger ya = BigInteger.ModPow(g, xa, n);
            // Абонент B: Y_B = g^X_B mod n
            BigInteger yb = BigInteger.ModPow(g, xb, n);

            // Общий секретный ключ: K_A = Y_B^X_A mod n и K_B = Y_A^X_B mod n
            BigInteger ka = BigInteger.ModPow(yb, xa, n);
            BigInteger kb = BigInteger.ModPow(ya, xb, n);

            Console.WriteLine();
            Console.WriteLine("--- Глобальные открытые параметры ---");
            Console.WriteLine($"n (простой модуль)         = {n}");
            Console.WriteLine($"g (первообразный корень)   = {g} (найден за {FormatElapsed(rootSw.Elapsed)})");

            Console.WriteLine();
            Console.WriteLine("--- Секретные ключи абонентов ---");
            Console.WriteLine($"X_A                        = {xa}");
            Console.WriteLine($"X_B                        = {xb}");

            Console.WriteLine();
            Console.WriteLine("--- Открытые ключи (передаются по каналу связи) ---");
            Console.WriteLine($"Y_A = g^X_A mod n          = {ya}");
            Console.WriteLine($"Y_B = g^X_B mod n          = {yb}");

            Console.WriteLine();
            Console.WriteLine("--- Вычисленные общие ключи ---");
            Console.WriteLine($"K_A = Y_B^X_A mod n        = {ka}");
            Console.WriteLine($"K_B = Y_A^X_B mod n        = {kb}");
            Console.WriteLine($"Ключи совпадают: {(ka == kb ? "ДА" : "НЕТ")}");
        }

        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ВВОДА И ФОРМАТИРОВАНИЯ
        static int ReadInt(string prompt, int min, int max, bool allowEmpty = false, int defaultValue = 0)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();

                if (allowEmpty && string.IsNullOrEmpty(input))
                    return defaultValue;

                if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Введите целое число в диапазоне от {min} до {max}.");
            }
        }

        static BigInteger ReadBigInteger(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();

                if (BigInteger.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out BigInteger value))
                    return value;

                Console.WriteLine("Некорректный формат целого числа. Попробуйте снова.");
            }
        }

        static BigInteger ReadOptionalGeneratedPrime(string prompt, int defaultBits)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();

                if (string.Equals(input, "g", StringComparison.OrdinalIgnoreCase))
                {
                    var gen = CryptoMath.GeneratePrimeWithStats(defaultBits, rounds: 12);
                    Console.WriteLine($"  -> Сгенерировано простое число ({defaultBits} бит): {gen.Prime}");
                    return gen.Prime;
                }

                if (BigInteger.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out BigInteger value))
                    return value;

                Console.WriteLine("Введите целое число или 'g' для автогенерации.");
            }
        }

        static string FormatElapsed(TimeSpan elapsed)
        {
            if (elapsed.TotalMilliseconds < 1000)
                return $"{elapsed.TotalMilliseconds:F3} мс";
            return $"{elapsed.TotalSeconds:F4} с ({elapsed.TotalMilliseconds:F1} мс)";
        }
    }
}