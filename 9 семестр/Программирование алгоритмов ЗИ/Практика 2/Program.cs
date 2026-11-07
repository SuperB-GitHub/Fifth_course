using static MyLibrary.MathUtils;
using static MyLibrary.StringUtils;

namespace Практика_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool contin = true;

            while (contin)
            {
                Console.Clear();

                // ===== Начало: ввод параметров и вывод всех точек ЭК =====
                Input_eab(out List<long> abm);
                TableXandY(abm, out List<long> xi, out List<long> yi);

                // ===== Меню выбора операции =====
                int choice;
                do
                {
                    Console.WriteLine("Выберите операцию:");
                    Console.WriteLine("1. Сложение точек");
                    Console.WriteLine("2. Вычитание точек");
                    Console.WriteLine("3. Умножение точки (2P)");
                    Console.WriteLine("4. Скалярное умножение точки (nP)");
                    Console.WriteLine("5. Деление точки (P / Q)");
                    Console.Write("Ваш выбор: ");
                }
                while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 5);

                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        {
                            // Сложение: P + Q
                            Input_PQ(out Coords p, abm, true);
                            Input_PQ(out Coords q, abm, false);
                            Console.WriteLine($"\nРезультат: P{p.print()} + Q{q.print()}");
                            Coords r = AddFunc(p, q, abm);
                            Console.WriteLine($"R = {r.print()}\n");
                            break;
                        }

                    case 2:
                        {
                            // Вычитание: P - Q = P + (-Q)
                            Input_PQ(out Coords p, abm, true);
                            Input_PQ(out Coords q, abm, false);
                            Coords minusQ = q.invers(abm[2]);
                            Console.WriteLine($"\nРезультат: P{p.print()} - Q{q.print()} = P{p.print()} + (-Q){minusQ.print()}");
                            Coords r = AddFunc(p, minusQ, abm);
                            Console.WriteLine($"R = {r.print()}\n");
                            break;
                        }

                    case 3:
                        {
                            // Умножение точки на 2: 2P
                            Input_PQ(out Coords p, abm, true);
                            Console.WriteLine($"\nРезультат: 2 * P{p.print()}");
                            Coords r = MulFunc(p, abm);
                            Console.WriteLine($"2P = {r.print()}\n");
                            break;
                        }

                    case 4:
                        {
                            // Скалярное умножение: nP
                            Input_PQ(out Coords p, abm, true);
                            Input_n(out long n);
                            Console.WriteLine($"\nРезультат: {n} * P{p.print()}");
                            Coords r = SkalMul(p, n, abm);
                            Console.WriteLine($"{n}P = {r.print()}\n");
                            break;
                        }

                    case 5:
                        {
                            // Деление точки: P / Q = P * Q^(-1)
                            // Q^(-1) — обратная точка по x (отражение по Oy): (x, -y)
                            Input_PQ(out Coords p, abm, true);
                            Input_PQ(out Coords q, abm, false);
                            Coords invQ = q.invers(abm[2]);
                            Console.WriteLine($"\nРезультат: P{p.print()} / Q{q.print()} = P{p.print()} * Q⁻¹{invQ.print()}");
                            Coords r = AddFunc(p, invQ, abm);
                            Console.WriteLine($"R = {r.print()}\n");
                            break;
                        }
                }

                contin = OutputEnd();
            }
        }

        // ======================= Функции ввода/вывода =======================
        static void Input_PQ(out Coords t, List<long> abm, bool PorQ)
        {
            int cursorTop = Console.CursorTop;

            Console.Write($"Введите значения для x и y от {(PorQ ? "P" : "Q")} через пробел: ");
            string input = Console.ReadLine()!.Trim();
            while (string.IsNullOrWhiteSpace(input))
            {
                Console.Write("Некорректный ввод. Введите целые числа: ");
                input = Console.ReadLine()!.Trim();
            }

            t = new Coords();
            t.insert(input.Split(' ')
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(long.Parse)
                .ToList());

            Console.SetCursorPosition(0, cursorTop);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, cursorTop);

            if (checkCoords(abm, t))
            {
                Console.WriteLine($"Значения подходят: {(PorQ ? "P" : "Q")}({t.x}; {t.y})");
            }
            else
            {
                Console.WriteLine($"Значения не подходят: {(PorQ ? "P" : "Q")}({t.x}; {t.y})");
                Input_PQ(out t, abm, PorQ);
            }
        }

        static void Input_eab(out List<long> abm)
        {
            int cursorTop = Console.CursorTop;

            Console.Write($"Введите значения a, b и m через пробел: ");
            string input = Console.ReadLine()!.Trim();
            while (string.IsNullOrWhiteSpace(input))
            {
                Console.Write("Некорректный ввод. Введите целые числа: ");
                input = Console.ReadLine()!.Trim();
            }

            abm = input.Split(' ')
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(long.Parse)
                .ToList();

            Console.SetCursorPosition(0, cursorTop);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, cursorTop);

            Console.WriteLine($"Полученное выражение: E{abm[2]}(a:{abm[0]}, b:{abm[1]}) => y² = x³ + {abm[0]}x + {abm[1]}");
        }

        static void Input_n(out long n)
        {
            int cursorTop = Console.CursorTop;

            Console.Write($"\nВведите значение скаляра: ");
            while (!long.TryParse(Console.ReadLine(), out n))
            {
                Console.SetCursorPosition(0, cursorTop);
                Console.Write(new string(' ', Console.WindowWidth));
                Console.SetCursorPosition(0, cursorTop);
                Console.Write("Некорректный ввод. Введите целое число: ");
            }
            Console.SetCursorPosition(0, cursorTop);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, cursorTop);

            Console.WriteLine($"Введено значение скаляра: {n}");
        }

        // ======================= Функции логики =======================
        static void TableXandY(List<long> abm, out List<long> xi, out List<long> yi)
        {
            xi = new List<long>();
            yi = new List<long>();
            List<long> num = new List<long>();
            for (int x_y = 0; x_y <= abm[2] - 1; x_y++)
            {
                num.Add(x_y);
                xi.Add(Mod(FastPowMod(x_y, 3, abm[2]) + abm[0] * x_y + abm[1], abm[2]));
                yi.Add(FastPowMod(x_y, 2, abm[2]));
            }

            Console.WriteLine("\nНайденные точки: ");
            HashSet<Coords> fine = new HashSet<Coords>();
            for (int x = 0; x <= xi.Count() - 1; x++)
            {
                for (int y = 0; y <= yi.Count() - 1; y++)
                {
                    Coords tmp = new Coords(x, y);
                    if (checkCoords(abm, tmp))
                    {
                        fine.Add(tmp);
                        Console.Write($"({x}, {y}) ");
                    }
                }
            }
            Console.WriteLine($"и O\nПЭК = {fine.Count() + 1}\n");
        }

        static bool checkCoords(List<long> abm, Coords xy)
        {
            long x = Mod(FastPowMod(xy.x, 3, abm[2]) + abm[0] * xy.x + abm[1], abm[2]);
            long y = FastPowMod(xy.y, 2, abm[2]);
            return x == y;
        }

        // Сложение P + Q (через формулы Виета)
        static Coords AddFunc(Coords P, Coords Q, List<long> abm)
        {
            long m = abm[2];
            Coords nul = new Coords(0, 0);

            if (Q.equals(nul))
                return P;
            if (P.equals(nul))
                return Q;
            if (P.equals(Q))
                return MulFunc(P, abm);

            long lambda1 = Q.y - P.y;
            long lambda2 = Q.x - P.x;

            if (lambda2 == 0)
                return new Coords(0, 0); // P = -Q => O

            long lambda = Mod(lambda1 * InversElem(Mod(lambda2, m), m), m);
            return JokeFunc(P, Q, m, lambda);
        }

        // Удвоение 2P
        static Coords MulFunc(Coords R, List<long> abm)
        {
            Coords nul = new Coords(0, 0);

            if (R.equals(nul))
                return R;

            long m = abm[2];
            long lambda1 = 3 * FastPowMod(R.x, 2, m) + abm[0];
            long lambda2 = 2 * R.y;

            if (Mod(lambda2, m) == 0)
                return nul;

            long lambda = Mod(lambda1 * InversElem(Mod(lambda2, m), m), m);
            return JokeFunc(R, R, m, lambda);
        }

        // Формулы сложения (теорема Виета для кубического уравнения)
        static Coords JokeFunc(Coords p, Coords q, long m, long lambda)
        {
            long x = Mod(FastPowMod(lambda, 2, m) - p.x - q.x, m);
            long y = Mod(lambda * (p.x - x) - p.y, m);
            return new Coords(x, y);
        }

        // Скалярное умножение nP (бинарный метод)
        static Coords SkalMul(Coords p, long n, List<long> abm)
        {
            List<long> bin = Convert.ToString(n, 2).Select(c => long.Parse(c.ToString())).ToList();

            Coords R = new Coords(0, 0);

            foreach (long item in bin)
            {
                R = MulFunc(R, abm);
                if (item == 1)
                    R = AddFunc(p, R, abm);
            }
            return R;
        }
    }
}