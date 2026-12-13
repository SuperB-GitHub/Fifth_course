using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Лабораторная_9.Models;

namespace Лабораторная_9;

internal sealed class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("   СТЕГАНОГРАФИЯ BMP (PU24-*.bmp) — МЕНЮ");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Внедрить сообщение (LSB-R / LSB-M / Hamming(7,4))");
            Console.WriteLine("2. Извлечь сообщение");
            Console.WriteLine("3. Пакетная генерация по рейтам (sweep для анализа сжатия)");
            Console.WriteLine("4. Рассчитать PSNR между оригиналом и стего-файлом");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");

            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        HandleEmbed();
                        break;
                    case "2":
                        HandleExtract();
                        break;
                    case "3":
                        HandleSweep();
                        break;
                    case "4":
                        HandlePsnr();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неизвестный пункт меню.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.ResetColor();
            }
        }
    }

    private static void HandleEmbed()
    {
        string inPath = PromptNonEmpty("Путь к входному BMP (например, PU24-1.bmp): ");
        string outPath = PromptNonEmpty("Путь к выходному BMP: ");
        StegoMethod method = PromptMethod();
        double rate = PromptDouble("Рейт внедрения (0.01..1.0): ", 0.5);
        int seed = PromptInt("Ключ / seed ГПСЧ: ", 42);

        Console.WriteLine("Источник сообщения: [1] Текст, [2] Файл, [3] Случайные байты под рейт");
        string srcChoice = (Console.ReadLine() ?? "3").Trim();

        BmpContainer bmp = BmpContainer.Load(inPath);
        byte[] msg;

        if (srcChoice == "1")
        {
            Console.Write("Введите текст: ");
            string text = Console.ReadLine() ?? string.Empty;
            msg = StegoEngine.ReadMessageFromFileOrText(null, text, 0, seed);
        }
        else if (srcChoice == "2")
        {
            string msgFile = PromptNonEmpty("Путь к файлу сообщения: ");
            msg = StegoEngine.ReadMessageFromFileOrText(msgFile, null, 0, seed);
        }
        else
        {
            int activeBytes = Math.Max(1, (int)Math.Floor(bmp.GetSampleByteIndices().Count * rate));
            int maxMsgBits = method == StegoMethod.Hamming74
                ? Math.Max(8, ((activeBytes / 7) * 4 - 32) & ~7)
                : Math.Max(8, (activeBytes - 32) & ~7);
            int defaultBytes = Math.Max(1, maxMsgBits / 8);
            int byteCount = PromptInt($"Число случайных байт (рекомендуемо до {defaultBytes}): ", defaultBytes);
            msg = StegoEngine.GenerateRandomMessage(byteCount, seed);
        }

        BmpContainer original = BmpContainer.Load(inPath);
        StegoEngine.Embed(bmp, method, rate, msg, seed, out int embeddedBits, out int changedBytes);
        File.WriteAllBytes(outPath, bmp.RawBytes);
        double psnr = StegoEngine.ComputePsnr(original, bmp);

        Console.WriteLine($"Готово: {outPath}");
        Console.WriteLine($"Метод: {method}, Рейт: {rate:F4}, Байт сообщения: {msg.Length} ({embeddedBits} бит)");
        Console.WriteLine($"Изменено байт контейнера: {changedBytes}, PSNR: {psnr:F2} dB");
    }

    private static void HandleExtract()
    {
        string inPath = PromptNonEmpty("Путь к стего-BMP: ");
        StegoMethod method = PromptMethod();
        double rate = PromptDouble("Рейт внедрения (0.01..1.0): ", 0.5);
        int seed = PromptInt("Ключ / seed ГПСЧ: ", 42);

        Console.Write("Сохранить извлечённые данные в файл? (пусто — вывести в консоль): ");
        string? outFile = Console.ReadLine()?.Trim();

        BmpContainer bmp = BmpContainer.Load(inPath);
        byte[] extracted = StegoEngine.Extract(bmp, method, rate, seed);

        if (!string.IsNullOrWhiteSpace(outFile))
        {
            File.WriteAllBytes(outFile, extracted);
            Console.WriteLine($"Извлечено {extracted.Length} байт -> {outFile}");
        }
        else
        {
            using var sha = SHA256.Create();
            string hash = Convert.ToHexString(sha.ComputeHash(extracted))[..16];
            Console.WriteLine($"Извлечено байт: {extracted.Length}, SHA256(16): {hash}");

            string text = Encoding.UTF8.GetString(extracted);
            bool isText = true;
            foreach (char c in text)
            {
                if (char.IsControl(c) && c != '\r' && c != '\n' && c != '\t')
                {
                    isText = false;
                    break;
                }
            }

            if (isText)
                Console.WriteLine($"Текст: {text}");
        }
    }

    private static void HandleSweep()
    {
        string inPath = PromptNonEmpty("Путь к исходному BMP: ");
        string outDir = PromptWithDefault("Папка для результатов: ", "sweep_out");
        StegoMethod method = PromptMethod();
        string ratesRaw = PromptWithDefault("Список рейтов через запятую: ", "0.1,0.25,0.5,0.75,1.0");
        int seed = PromptInt("Ключ / seed ГПСЧ: ", 42);

        Directory.CreateDirectory(outDir);
        string[] parts = ratesRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        BmpContainer orig = BmpContainer.Load(inPath);
        string baseName = Path.GetFileNameWithoutExtension(inPath);

        Console.WriteLine("file;method;rate;msg_bytes;changed_bytes;psnr_db;stego_path");
        foreach (string part in parts)
        {
            double r = double.Parse(part, CultureInfo.InvariantCulture);
            BmpContainer work = BmpContainer.Load(inPath);

            int activeBytes = Math.Max(1, (int)Math.Floor(work.GetSampleByteIndices().Count * r));
            int maxMsgBits = method == StegoMethod.Hamming74
                ? Math.Max(8, ((activeBytes / 7) * 4 - 32) & ~7)
                : Math.Max(8, (activeBytes - 32) & ~7);
            int byteLen = Math.Max(1, maxMsgBits / 8);
            byte[] msg = StegoEngine.GenerateRandomMessage(byteLen, seed);

            StegoEngine.Embed(work, method, r, msg, seed, out _, out int changed);
            string outFile = Path.Combine(outDir, $"{baseName}_{method}_{r.ToString("0.00", CultureInfo.InvariantCulture)}.bmp");
            File.WriteAllBytes(outFile, work.RawBytes);
            double psnr = StegoEngine.ComputePsnr(orig, work);

            Console.WriteLine(
                $"{Path.GetFileName(inPath)};{method};{r.ToString("0.00", CultureInfo.InvariantCulture)};{byteLen};{changed};{psnr.ToString("F2", CultureInfo.InvariantCulture)};{outFile}");
        }
    }

    private static void HandlePsnr()
    {
        string origPath = PromptNonEmpty("Путь к исходному BMP: ");
        string stegoPath = PromptNonEmpty("Путь к стего-BMP: ");

        BmpContainer orig = BmpContainer.Load(origPath);
        BmpContainer stego = BmpContainer.Load(stegoPath);
        double psnr = StegoEngine.ComputePsnr(orig, stego);
        Console.WriteLine($"PSNR: {psnr:F4} dB");
    }

    private static StegoMethod PromptMethod()
    {
        Console.WriteLine("Метод: [1] LSB-R, [2] LSB-M, [3] Hamming(7,4)");
        string input = (Console.ReadLine() ?? "1").Trim().ToLowerInvariant();
        return input switch
        {
            "1" or "lsb-r" or "lsbr" => StegoMethod.LsbR,
            "2" or "lsb-m" or "lsbm" => StegoMethod.LsbM,
            "3" or "hamming" or "hamming74" => StegoMethod.Hamming74,
            _ => throw new ArgumentException("Неизвестный выбор метода.")
        };
    }

    private static string PromptNonEmpty(string prompt)
    {
        Console.Write(prompt);
        string? val = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(val))
            throw new ArgumentException("Значение не может быть пустым.");
        return val;
    }

    private static string PromptWithDefault(string prompt, string defaultValue)
    {
        Console.Write(prompt);
        string? val = Console.ReadLine()?.Trim();
        return string.IsNullOrWhiteSpace(val) ? defaultValue : val;
    }

    private static int PromptInt(string prompt, int defaultValue)
    {
        Console.Write(prompt);
        string? raw = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(raw)) return defaultValue;
        return int.Parse(raw, CultureInfo.InvariantCulture);
    }

    private static double PromptDouble(string prompt, double defaultValue)
    {
        Console.Write(prompt);
        string? raw = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(raw)) return defaultValue;
        return double.Parse(raw.Replace(',', '.'), CultureInfo.InvariantCulture);
    }
}