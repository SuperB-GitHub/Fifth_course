using System;
using System.Text;

namespace VigenereCipherApp
{
    internal class Program
    {
        private const string EnglishAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string RussianAlphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

        static void Main(string[] args)
        {
            // Настройка корректного отображения кириллицы в консоли
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("==============================================");
                Console.WriteLine("   ШИФР ВИЖЕНЕРА (ПРОГРЕССИВНЫЙ КЛЮЧ)");
                Console.WriteLine("==============================================");
                Console.WriteLine("1. Зашифровать текст");
                Console.WriteLine("2. Расшифровать текст");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите действие: ");

                string? choice = Console.ReadLine()?.Trim();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1":
                    case "2":
                        bool isEncrypt = (choice == "1");
                        ProcessCustomInput(isEncrypt);
                        break;
                    default:
                        Console.WriteLine("Неверный ввод. Нажмите любую клавишу для повтора...");
                        Console.ReadKey();
                        break;
                }

                Console.WriteLine("\nНажмите Enter, чтобы продолжить...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        private static void ProcessCustomInput(bool isEncrypt)
        {
            Console.Write($"\nВведите текст для {(isEncrypt ? "шифрования" : "расшифрования")}: ");
            string? text = Console.ReadLine();

            if (string.IsNullOrEmpty(text))
            {
                Console.WriteLine("Текст не может быть пустым!");
                return;
            }

            Console.Write("Введите ключевое слово: ");
            string? key = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(key))
            {
                Console.WriteLine("Ключ не может быть пустым!");
                return;
            }

            try
            {
                string result = ProcessVigenereProgressive(text, key, isEncrypt);
                Console.WriteLine($"\nРезультат: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        /// <summary>
        /// Основной метод шифрования/дешифрования с прогрессивной схемой ключа
        /// </summary>
        public static string ProcessVigenereProgressive(string text, string key, bool isEncrypt)
        {
            StringBuilder result = new();
            StringBuilder M = new("M: ");
            StringBuilder K = new("K: ");
            StringBuilder C = new("C: ");

            string cleanKey = key.ToUpper();
            int keyLength = cleanKey.Length;

            int letterIndex = 0;

            foreach (char ch in text)
            {
                string? alphabet = GetAlphabet(ch);

                if (alphabet == null)
                {
                    result.Append(ch);
                    M.Append(ch);
                    K.Append(ch);
                    C.Append(ch);
                    continue;
                }

                bool isUpper = char.IsUpper(ch);
                char upperChar = char.ToUpper(ch);
                M.Append(upperChar);

                int textCharPos = alphabet.IndexOf(upperChar);

                int blockIteration = letterIndex / keyLength;

                char rawKeyChar = cleanKey[letterIndex % keyLength];
                string? keyAlphabet = GetAlphabet(rawKeyChar);

                if (keyAlphabet == null)
                {
                    throw new InvalidOperationException($"Символ ключа '{rawKeyChar}' не принадлежит поддерживаемым алфавитам.");
                }

                int baseKeyShift = keyAlphabet.IndexOf(rawKeyChar);

                int effectiveShift = (baseKeyShift + blockIteration) % alphabet.Length;

                K.Append(alphabet[effectiveShift]);

                int newPos;
                if (isEncrypt)
                {
                    newPos = (textCharPos + effectiveShift) % alphabet.Length;
                }
                else
                {
                    newPos = (textCharPos - effectiveShift + alphabet.Length) % alphabet.Length;
                }

                char transformedChar = alphabet[newPos];
                C.Append(transformedChar);
                result.Append(isUpper ? transformedChar : char.ToLower(transformedChar));

                letterIndex++;
            }

            Console.WriteLine($"\n{M}\n{K}\n{C}");

            return result.ToString();
        }

        private static string? GetAlphabet(char c)
        {
            char upper = char.ToUpper(c);
            if (EnglishAlphabet.Contains(upper)) return EnglishAlphabet;
            if (RussianAlphabet.Contains(upper)) return RussianAlphabet;
            return null;
        }
    }
}