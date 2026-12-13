namespace Лабораторная_работа_3;

public static class ShamirScheme
{
    /// <summary>
    /// Разделяет секрет S на n долей с порогом k: y(x) = S + c1*x + c2*x^2 + ... + c_{k-1}*x^{k-1}
    /// </summary>
    public static List<ShamirShare> Split(double secret, int k, int n, int? seed = null)
    {
        if (k < 1 || n < k)
            throw new ArgumentException("Требуется 1 <= k <= n.");

        var rng = seed.HasValue ? new Random(seed.Value) : Random.Shared;
        var coeffs = new double[k];
        coeffs[0] = secret;
        for (int i = 1; i < k; i++)
            coeffs[i] = rng.Next(1, 50);

        var shares = new List<ShamirShare>(n);
        for (int i = 1; i <= n; i++)
        {
            double x = i;
            double y = EvaluatePolynomial(coeffs, x);
            shares.Add(new ShamirShare(x, y));
        }

        return shares;
    }

    private static double EvaluatePolynomial(double[] coeffs, double x)
    {
        double result = 0;
        double power = 1;
        for (int i = 0; i < coeffs.Length; i++)
        {
            result += coeffs[i] * power;
            power *= x;
        }

        return result;
    }

    /// <summary>
    /// Восстанавливает секрет S = F(0) по k точкам с помощью интерполяционного полинома Лагранжа.
    /// </summary>
    public static double RecoverSecret(IReadOnlyList<ShamirShare> shares)
    {
        if (shares == null || shares.Count == 0)
            throw new ArgumentException("Список долей пуст.");

        double secret = 0;
        int k = shares.Count;

        for (int i = 0; i < k; i++)
        {
            double xi = shares[i].X;
            double yi = shares[i].Y;
            double basisAtZero = 1.0;

            for (int j = 0; j < k; j++)
            {
                if (i == j) continue;
                double xj = shares[j].X;
                double denom = xi - xj;
                if (Math.Abs(denom) < 1e-12)
                    throw new InvalidOperationException("Обнаружены совпадающие координаты X.");

                basisAtZero *= (0.0 - xj) / denom;
            }

            secret += yi * basisAtZero;
        }

        return secret;
    }
}
