using System.Security.Cryptography;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("===== Лабораторная №7. Асимметричное шифрование (RSA-2048) =====");
            Console.WriteLine("  1. Сгенерировать пару ключей (открытый + закрытый)");
            Console.WriteLine("  2. Зашифровать файл открытым ключом");
            Console.WriteLine("  3. Расшифровать файл закрытым ключом");
            Console.WriteLine("  0. Выход");
            Console.Write("Выбор: ");

            string? choice = Console.ReadLine();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1": MenuGenerateKeys(); break;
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
    static void MenuGenerateKeys()
    {
        Console.Write("Путь для открытого ключа  (например pub.key): ");
        string pubFile = ReadPath();

        Console.Write("Путь для закрытого ключа (например priv.key): ");
        string privFile = ReadPath();

        using var rsa = RSA.Create(2048);
        var pub = rsa.ExportParameters(false);
        var priv = rsa.ExportParameters(true);

        File.WriteAllBytes(pubFile, Serialize(pub));
        File.WriteAllBytes(privFile, Serialize(priv));

        Console.WriteLine($"[OK] Открытый ключ  -> {pubFile}");
        Console.WriteLine($"[OK] Закрытый ключ  -> {privFile}");
    }

    // ---------- Пункт 2 ----------
    static void MenuEncrypt()
    {
        Console.Write("Файл открытого ключа: ");
        string pubFile = ReadPath();

        Console.Write("Исходный файл: ");
        string inFile = ReadPath();

        Console.Write("Куда сохранить шифртекст: ");
        string outFile = ReadPath();

        var pub = Deserialize(File.ReadAllBytes(pubFile));
        using var rsa = RSA.Create();
        rsa.ImportParameters(pub);

        using var aes = Aes.Create();
        aes.KeySize = 256;
        aes.GenerateKey();
        aes.GenerateIV();

        byte[] encKey = rsa.Encrypt(aes.Key, RSAEncryptionPadding.OaepSHA256);

        using var fin = new FileStream(inFile, FileMode.Open, FileAccess.Read);
        using var fout = new FileStream(outFile, FileMode.Create, FileAccess.Write);
        using var bw = new BinaryWriter(fout);

        bw.Write(encKey.Length);
        bw.Write(encKey);
        bw.Write(aes.IV);

        using var encryptor = aes.CreateEncryptor();
        using var cs = new CryptoStream(fout, encryptor, CryptoStreamMode.Write);
        fin.CopyTo(cs);
        cs.FlushFinalBlock();

        Console.WriteLine($"[OK] Зашифровано: {inFile} -> {outFile} (RSA-2048 + AES-256)");
    }

    // ---------- Пункт 3 ----------
    static void MenuDecrypt()
    {
        Console.Write("Файл закрытого ключа: ");
        string privFile = ReadPath();

        Console.Write("Зашифрованный файл: ");
        string inFile = ReadPath();

        Console.Write("Куда сохранить расшифрованное: ");
        string outFile = ReadPath();

        var priv = Deserialize(File.ReadAllBytes(privFile));
        using var rsa = RSA.Create();
        rsa.ImportParameters(priv);

        using var fin = new FileStream(inFile, FileMode.Open, FileAccess.Read);
        using var br = new BinaryReader(fin);

        int encKeyLen = br.ReadInt32();
        byte[] encKey = br.ReadBytes(encKeyLen);
        byte[] iv = br.ReadBytes(16);

        byte[] aesKey = rsa.Decrypt(encKey, RSAEncryptionPadding.OaepSHA256);

        using var aes = Aes.Create();
        aes.Key = aesKey;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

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

    static readonly string[] FieldOrder =
    {
        "Modulus","Exponent","P","Q","DP","DQ","InverseQ","D"
    };

    static byte[] Serialize(RSAParameters p)
    {
        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);
        bw.Write(FieldOrder.Length);
        foreach (var name in FieldOrder)
        {
            byte[]? val = name switch
            {
                "Modulus" => p.Modulus,
                "Exponent" => p.Exponent,
                "P" => p.P,
                "Q" => p.Q,
                "DP" => p.DP,
                "DQ" => p.DQ,
                "InverseQ" => p.InverseQ,
                "D" => p.D,
                _ => null
            };
            if (val == null) bw.Write(-1);
            else { bw.Write(val.Length); bw.Write(val); }
        }
        return ms.ToArray();
    }

    static RSAParameters Deserialize(byte[] data)
    {
        using var ms = new MemoryStream(data);
        using var br = new BinaryReader(ms);
        int count = br.ReadInt32();
        var p = new RSAParameters();
        for (int i = 0; i < count; i++)
        {
            int len = br.ReadInt32();
            byte[]? val = null;
            if (len >= 0) val = br.ReadBytes(len);
            switch (FieldOrder[i])
            {
                case "Modulus": p.Modulus = val; break;
                case "Exponent": p.Exponent = val; break;
                case "P": p.P = val; break;
                case "Q": p.Q = val; break;
                case "DP": p.DP = val; break;
                case "DQ": p.DQ = val; break;
                case "InverseQ": p.InverseQ = val; break;
                case "D": p.D = val; break;
            }
        }
        return p;
    }
}