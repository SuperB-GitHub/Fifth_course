using System.Globalization;
using System.Text;

namespace Лабораторная_работа_3;

internal static class Program
{
    private static void Main()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("=== ЛАБОРАТОРНАЯ РАБОТА 3: ПОРОГОВОЕ РАЗДЕЛЕНИЕ СЕКРЕТА ===");
            Console.WriteLine("1. Автозаполнение и решение по номеру варианта (1..8, Шамир и Блэкли)");
            Console.WriteLine("2. Ручной ввод долей по схеме Шамира (пары {x; y})");
            Console.WriteLine("3. Ручной ввод долей по схеме Блэкли (четвёрки {a1, a2, a3, y})");
            Console.WriteLine("4. Демонстрация разделения и восстановления своего слова");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");

            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        SolvePresetVariant();
                        break;
                    case "2":
                        RecoverWordShamir();
                        break;
                    case "3":
                        RecoverWordBlakley();
                        break;
                    case "4":
                        DemoCustomWord();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор.\n");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}\n");
            }
        }
    }

    private static void SolvePresetVariant()
    {
        int variantNum = ReadInt("Введите номер варианта (1..8): ", 1, 8);
        int kShamir = ReadInt("Порог k для схемы Шамира (3 или 5): ", 1, 5);
        int kBlakley = ReadInt("Порог k для схемы Блэкли (обычно 3): ", 3, 4);

        var variant = VariantCatalog.Variants[variantNum];
        Console.WriteLine($"\n--- Вариант {variant.VariantNumber} (ожидаемое слово: {variant.ExpectedWord}) ---");

        var shamirWord = new StringBuilder();
        Console.WriteLine($"\n[Схема Шамира, k = {kShamir}]");
        for (int i = 0; i < variant.ShamirByChar.Count; i++)
        {
            var shares = variant.ShamirByChar[i].Take(kShamir).ToList();
            double recovered = ShamirScheme.RecoverSecret(shares);
            int code = (int)Math.Round(recovered);
            char ch = DecodeCode(code);
            shamirWord.Append(ch);

            string used = string.Join(", ", shares.Select(s => $"{{{s.X};{s.Y}}}"));
            Console.WriteLine($"  X{i + 1}: доли [{used}] -> S = {recovered:F2} (код {code}) -> '{ch}'");
        }

        var blakleyWord = new StringBuilder();
        Console.WriteLine($"\n[Схема Блэкли, k = {kBlakley}]");
        for (int i = 0; i < variant.BlakleyByChar.Count; i++)
        {
            var shares = variant.BlakleyByChar[i].Take(kBlakley).ToList();
            double recovered = BlakleyScheme.RecoverSecret(shares);
            int code = (int)Math.Round(recovered);
            char ch = DecodeCode(code);
            blakleyWord.Append(ch);

            string used = string.Join("; ", shares.Select(s => $"{{{s.A1},{s.A2},{s.A3},{s.Y}}}"));
            Console.WriteLine($"  X{i + 1}: доли [{used}] -> S = {recovered:F2} (код {code}) -> '{ch}'");
        }

        Console.WriteLine($"\nИтог (Шамир):  {shamirWord}");
        Console.WriteLine($"Итог (Блэкли): {blakleyWord}\n");
    }

    private static char DecodeCode(int code)
    {
        if (code is >= 192 and <= 255)
        {
            var cp1251 = Encoding.GetEncoding(1251);
            string s = cp1251.GetString(new[] { (byte)code });
            if (s.Length > 0) return s[0];
        }
        return (char)code;
    }

    private static void RecoverWordShamir()
    {
        int charCount = ReadInt("Сколько символов (X1..Xm) в слове вашего варианта? ", 1, 32);
        int k = ReadInt("Сколько долей использовать для восстановления (например, 3 или 5)? ", 1, 10);

        var sb = new StringBuilder();
        for (int idx = 0; idx < charCount; idx++)
        {
            Console.WriteLine($"--- Символ X{idx + 1}: введите {k} долей в формате x;y (например: 1;228) ---");
            var shares = new List<ShamirShare>(k);
            for (int s = 0; s < k; s++)
            {
                string line = ReadNonEmpty($"  Доля {s + 1}: ");
                shares.Add(ParseShamirShare(line));
            }

            double recovered = ShamirScheme.RecoverSecret(shares);
            int code = (int)Math.Round(recovered);
            char ch = DecodeCode(code);
            sb.Append(ch);
            Console.WriteLine($"  Восстановлено значение: {recovered:F4} -> код {code} -> '{ch}'");
        }

        Console.WriteLine($"\nИтоговое восстановленное слово (Шамир): {sb}\n");
    }

    private static void RecoverWordBlakley()
    {
        int charCount = ReadInt("Сколько символов (X1..Xm) в слове вашего варианта? ", 1, 32);
        int k = ReadInt("Сколько долей использовать для восстановления (обычно 3)? ", 3, 10);

        var sb = new StringBuilder();
        for (int idx = 0; idx < charCount; idx++)
        {
            Console.WriteLine($"--- Символ X{idx + 1}: введите {k} долей в формате a1,a2,a3,y (например: 15,21,21,3195) ---");
            var shares = new List<BlakleyShare>(k);
            for (int s = 0; s < k; s++)
            {
                string line = ReadNonEmpty($"  Доля {s + 1}: ");
                shares.Add(ParseBlakleyShare(line));
            }

            double recovered = BlakleyScheme.RecoverSecret(shares);
            int code = (int)Math.Round(recovered);
            char ch = DecodeCode(code);
            sb.Append(ch);
            Console.WriteLine($"  Восстановлено значение S: {recovered:F4} -> код {code} -> '{ch}'");
        }

        Console.WriteLine($"\nИтоговое восстановленное слово (Блэкли): {sb}\n");
    }

    private static void DemoCustomWord()
    {
        string word = ReadNonEmpty("Введите слово (латиница/ASCII, например SECRET): ");
        int k = ReadInt("Порог k (например, 3): ", 2, 10);
        int n = ReadInt("Общее число долей n (например, 5): ", k, 15);

        Console.WriteLine("\n[Схема Шамира]");
        var shamirRecovered = new StringBuilder();
        for (int i = 0; i < word.Length; i++)
        {
            int secret = word[i];
            var shares = ShamirScheme.Split(secret, k, n, seed: 100 + i);
            double rec = ShamirScheme.RecoverSecret(shares.Take(k).ToList());
            char recChar = (char)(int)Math.Round(rec);
            shamirRecovered.Append(recChar);

            string formattedShares = string.Join(", ", shares.Select(s => $"{{{s.X};{s.Y}}}"));
            Console.WriteLine($"Символ '{word[i]}' (код {secret}): доли = {formattedShares} -> восстановлено '{recChar}'");
        }

        Console.WriteLine("\n[Схема Блэкли]");
        var blakleyRecovered = new StringBuilder();
        for (int i = 0; i < word.Length; i++)
        {
            int secret = word[i];
            var shares = BlakleyScheme.Split3D(secret, n, x2: 2, x3: 5, seed: 200 + i);
            double rec = BlakleyScheme.RecoverSecret(shares.Take(3).ToList());
            char recChar = (char)(int)Math.Round(rec);
            blakleyRecovered.Append(recChar);

            string formattedShares = string.Join("; ", shares.Select(s => $"{{{s.A1},{s.A2},{s.A3},{s.Y}}}"));
            Console.WriteLine($"Символ '{word[i]}' (код {secret}): доли = {formattedShares} -> восстановлено '{recChar}'");
        }

        Console.WriteLine($"\nРезультат Шамира: {shamirRecovered}");
        Console.WriteLine($"Результат Блэкли: {blakleyRecovered}\n");
    }

    private static ShamirShare ParseShamirShare(string input)
    {
        string cleaned = input.Trim().Trim('{', '}', '(', ')');
        char sep = cleaned.Contains(';') ? ';' : ',';
        var parts = cleaned.Split(sep, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length != 2)
            throw new FormatException("Ожидается формат x;y");

        double x = double.Parse(parts[0], CultureInfo.InvariantCulture);
        double y = double.Parse(parts[1], CultureInfo.InvariantCulture);
        return new ShamirShare(x, y);
    }

    private static BlakleyShare ParseBlakleyShare(string input)
    {
        string cleaned = input.Trim().Trim('{', '}', '(', ')');
        char sep = cleaned.Contains(';') ? ';' : ',';
        var parts = cleaned.Split(sep, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length != 4)
            throw new FormatException("Ожидается формат a1,a2,a3,y");

        return new BlakleyShare(
            double.Parse(parts[0], CultureInfo.InvariantCulture),
            double.Parse(parts[1], CultureInfo.InvariantCulture),
            double.Parse(parts[2], CultureInfo.InvariantCulture),
            double.Parse(parts[3], CultureInfo.InvariantCulture)
        );
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine()?.Trim(), out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"Введите целое число от {min} до {max}.");
        }
    }

    private static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s))
                return s.Trim();
            Console.WriteLine("Строка не должна быть пустой.");
        }
    }
}