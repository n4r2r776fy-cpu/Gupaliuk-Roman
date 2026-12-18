using System.Globalization;
using System.Text;

namespace Task4Csharp;

public sealed class QuadraticSolver
{
    public string Solve(double a, double b, double c)
    {
        var steps = new StringBuilder();
        steps.AppendLine($"Рівняння: {Format(a)}x² + {Format(b)}x + {Format(c)} = 0");

        // Якщо старший коефіцієнт нульовий, розглядаємо вироджений лінійний випадок.
        if (a == 0)
        {
            steps.AppendLine("Оскільки a = 0, рівняння є лінійним.");

            if (b == 0)
            {
                steps.AppendLine(c == 0
                    ? "0 = 0 — рівність виконується для будь-якого x."
                    : $"0 = {Format(-c)} — рівність неможлива, коренів немає.");
                return steps.ToString();
            }

            var linearRoot = -c / b;
            steps.AppendLine($"x = −c / b = {Format(-c)} / {Format(b)} = {Format(linearRoot)}");
            steps.AppendLine($"Відповідь: x = {Format(linearRoot)}");
            return steps.ToString();
        }

        var discriminant = b * b - 4 * a * c;
        steps.AppendLine($"Дискримінант: D = b² − 4ac = {Format(b)}² − 4 · {Format(a)} · {Format(c)} = {Format(discriminant)}");

        if (!double.IsFinite(discriminant))
        {
            steps.AppendLine("Не вдалося обчислити дискримінант: результат виходить за межі числового діапазону.");
            return steps.ToString();
        }

        // Знак дискримінанта визначає кількість і тип коренів.
        if (discriminant > 0)
        {
            var squareRoot = Math.Sqrt(discriminant);
            var firstRoot = (-b + squareRoot) / (2 * a);
            var secondRoot = (-b - squareRoot) / (2 * a);
            steps.AppendLine($"D > 0, отже є два дійсні корені.");
            steps.AppendLine($"x₁ = (−b + √D) / 2a = {Format(firstRoot)}");
            steps.AppendLine($"x₂ = (−b − √D) / 2a = {Format(secondRoot)}");
            steps.AppendLine($"Відповідь: x₁ = {Format(firstRoot)}, x₂ = {Format(secondRoot)}");
        }
        else if (discriminant == 0)
        {
            var root = -b / (2 * a);
            steps.AppendLine("D = 0, отже рівняння має один подвійний корінь.");
            steps.AppendLine($"x = −b / 2a = {Format(root)}");
            steps.AppendLine($"Відповідь: x = {Format(root)}");
        }
        else
        {
            var realPart = -b / (2 * a);
            var imaginaryPart = Math.Sqrt(-discriminant) / Math.Abs(2 * a);
            steps.AppendLine("D < 0, дійсних коренів немає; записуємо комплексні корені.");
            steps.AppendLine($"Re(x) = −b / 2a = {Format(realPart)}");
            steps.AppendLine($"Im(x) = √(−D) / |2a| = {Format(imaginaryPart)}");
            steps.AppendLine($"Відповідь: x₁ = {Format(realPart)} + {Format(imaginaryPart)}i, x₂ = {Format(realPart)} − {Format(imaginaryPart)}i");
        }

        return steps.ToString();
    }

    private static string Format(double value) =>
        value.ToString("G", CultureInfo.CurrentCulture);
}
