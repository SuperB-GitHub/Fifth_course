namespace Лабораторная_работа_3;

public static class BlakleyScheme
{
    /// <summary>
    /// Для k=3 строит n гиперплоскостей вида: a1*S + a2*x2 + a3*x3 = y,
    /// где S — секрет, а (x2, x3) — фиксированная точка пространства.
    /// </summary>
    public static List<BlakleyShare> Split3D(double secret, int n, double x2 = 2, double x3 = 5, int? seed = null)
    {
        if (n < 3)
            throw new ArgumentException("Для k=3 требуется n >= 3.");

        var rng = seed.HasValue ? new Random(seed.Value) : Random.Shared;
        var shares = new List<BlakleyShare>(n);

        for (int i = 0; i < n; i++)
        {
            double a1 = rng.Next(1, 20);
            double a2 = rng.Next(1, 20);
            double a3 = rng.Next(1, 20);
            double y = a1 * secret + a2 * x2 + a3 * x3;
            shares.Add(new BlakleyShare(a1, a2, a3, y));
        }

        return shares;
    }

    /// <summary>
    /// Решает систему k уравнений методом Гаусса с выбором главного элемента и возвращает S (первую координату).
    /// </summary>
    public static double RecoverSecret(IReadOnlyList<BlakleyShare> shares)
    {
        int k = shares.Count;
        if (k < 3)
            throw new ArgumentException("Для восстановления в 3D-схеме Блэкли нужно минимум 3 доли.");

        var m = new double[k, k + 1];
        for (int row = 0; row < k; row++)
        {
            m[row, 0] = shares[row].A1;
            m[row, 1] = shares[row].A2;
            m[row, 2] = shares[row].A3;
            m[row, 3] = shares[row].Y;
        }

        double[] solution = SolveGaussian(m, k);
        return solution[0];
    }

    private static double[] SolveGaussian(double[,] a, int n)
    {
        for (int col = 0; col < n; col++)
        {
            int pivotRow = col;
            double maxVal = Math.Abs(a[col, col]);
            for (int row = col + 1; row < n; row++)
            {
                double val = Math.Abs(a[row, col]);
                if (val > maxVal)
                {
                    maxVal = val;
                    pivotRow = row;
                }
            }

            if (maxVal < 1e-9)
                throw new InvalidOperationException("Система вырождена или уравнения линейно зависимы.");

            if (pivotRow != col)
            {
                for (int j = col; j <= n; j++)
                    (a[col, j], a[pivotRow, j]) = (a[pivotRow, j], a[col, j]);
            }

            for (int row = col + 1; row < n; row++)
            {
                double factor = a[row, col] / a[col, col];
                for (int j = col; j <= n; j++)
                    a[row, j] -= factor * a[col, j];
            }
        }

        var x = new double[n];
        for (int row = n - 1; row >= 0; row--)
        {
            double sum = a[row, n];
            for (int j = row + 1; j < n; j++)
                sum -= a[row, j] * x[j];
            x[row] = sum / a[row, row];
        }

        return x;
    }
}
