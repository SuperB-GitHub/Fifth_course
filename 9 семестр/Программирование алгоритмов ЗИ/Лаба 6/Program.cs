using System.Security.Cryptography;

class Program
{
    // Формат файла ключа:
    //   [int32 lenKey][Key][int32 lenIV][IV]
    // AES-256: Key = 32 байта, IV = 16 байт.

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("===== Лабораторная №6. Симметричное шифрование (AES-256) =====");
            Console.WriteLine("  1. Сгенерировать ключ и сохранить в файл");
            Console.WriteLine("  2. Зашифровать файл");
            Console.WriteLine("  3. Расшифровать файл");
            Console.WriteLine("  0. Выход");
            Console.Write("Выбор: ");

            string? choice = Console.ReadLine();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1": MenuGenerateKey(); break;
                    case "2": MenuEncrypt(); break;
                    case "3": MenuDecrypt(); break;
                    case "0": return;
                    default: Console.WriteLine("Нет такого пункта."); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ОШИБКА] {ex.GetType().Name}: {ex.Message}");
            }
        }
    }

    // ---------- Пункт 1 ----------
    static void MenuGenerateKey()
    {
        Console.Write("Путь к файлу для сохранения ключа (например key.bin): ");
        string path = ReadPath();

        using var aes = Aes.Create();
        aes.KeySize = 256;
        aes.GenerateKey();
        aes.GenerateIV();

        SaveKey(path, aes.Key, aes.IV);
    }

    // ---------- Пункт 2 ----------
    static void MenuEncrypt()
    {
        Console.Write("Файл с ключом: ");
        string keyFile = ReadPath();

        Console.Write("Исходный файл: ");
        string inFile = ReadPath();

        Console.Write("Куда сохранить шифртекст: ");
        string outFile = ReadPath();

        var (key, iv) = LoadKey(keyFile);

        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var fin = new FileStream(inFile, FileMode.Open, FileAccess.Read);
        using var fout = new FileStream(outFile, FileMode.Create, FileAccess.Write);
        using var encryptor = aes.CreateEncryptor();
        using var cs = new CryptoStream(fout, encryptor, CryptoStreamMode.Write);
        fin.CopyTo(cs);
        cs.FlushFinalBlock();

        Console.WriteLine($"[OK] Зашифровано: {inFile} -> {outFile}");
    }

    // ---------- Пункт 3 ----------
    static void MenuDecrypt()
    {
        Console.Write("Файл с ключом: ");
        string keyFile = ReadPath();

        Console.Write("Зашифрованный файл: ");
        string inFile = ReadPath();

        Console.Write("Куда сохранить расшифрованное: ");
        string outFile = ReadPath();

        var (key, iv) = LoadKey(keyFile);

        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var fin = new FileStream(inFile, FileMode.Open, FileAccess.Read);
        using var fout = new FileStream(outFile, FileMode.Create, FileAccess.Write);
        using var decryptor = aes.CreateDecryptor();
        using var cs = new CryptoStream(fin, decryptor, CryptoStreamMode.Read);
        cs.CopyTo(fout);

        Console.WriteLine($"[OK] Расшифровано: {inFile} -> {outFile}");
    }

    // ---------- Служебное ----------
    static string ReadPath()
    {
        while (true)
        {
            string s = (Console.ReadLine() ?? "").Trim().Trim('"');
            if (s.Length > 0) return s;
            Console.Write("Путь не может быть пустым, повторите: ");
        }
    }

    static void SaveKey(string path, byte[] key, byte[] iv)
    {
        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        using var bw = new BinaryWriter(fs);
        bw.Write(key.Length); bw.Write(key);
        bw.Write(iv.Length); bw.Write(iv);
        Console.WriteLine($"[OK] Ключ сохранён в {path} (ключ {key.Length} байт, IV {iv.Length} байт)");
    }

    static (byte[] key, byte[] iv) LoadKey(string path)
    {
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
        using var br = new BinaryReader(fs);
        int klen = br.ReadInt32(); byte[] key = br.ReadBytes(klen);
        int ilen = br.ReadInt32(); byte[] iv = br.ReadBytes(ilen);
        Console.WriteLine($"[OK] Ключ загружен из {path}");
        return (key, iv);
    }
}