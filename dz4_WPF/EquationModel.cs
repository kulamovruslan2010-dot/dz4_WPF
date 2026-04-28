using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz4_WPF
{
    public class EquationModel
    {
        public static string Solve(string aStr, string bStr, string cStr)
        {
            // Валидация ввода
            var (errorA, a) = ValidateNumber("a", aStr);
            if (errorA != string.Empty) return errorA;

            var (errorB, b) = ValidateNumber("b", bStr);
            if (errorB != string.Empty) return errorB;

            var (errorC, c) = ValidateNumber("c", cStr);
            if (errorC != string.Empty) return errorC;

            // Решение квадратного уравнения
            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0) return "Уравнение имеет бесконечное количество решений.";
                    else return "Уравнение не имеет решений.";
                }
                else
                {
                    double x = -c / b;
                    return $"Линейное уравнение. Решение: x = {x:F4}";
                }
            }

            double discriminant = b * b - 4 * a * c;

            if (discriminant > 0)
            {
                double x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                double x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
                return $"Два корня: x₁ = {x1:F4}, x₂ = {x2:F4}";
            }
            else if (discriminant == 0)
            {
                double x = -b / (2 * a);
                return $"Один корень: x = {x:F4}";
            }
            else
            {
                double realPart = -b / (2 * a);
                double imaginaryPart = Math.Sqrt(-discriminant) / (2 * a);
                return $"Комплексные корни: x₁ = {realPart:F4} + {imaginaryPart:F4}i, x₂ = {realPart:F4} - {imaginaryPart:F4}i";
            }
        }

        private static (string, double) ValidateNumber(string nameVariable, string strNumber)
        {
            if (string.IsNullOrEmpty(strNumber))
                return ($"Переменная {nameVariable} пуста", 0);

            if (!double.TryParse(strNumber, out double number))
                return ($"Переменная {nameVariable} не является числом: {strNumber}", 0);

            return (string.Empty, number);
        }
    }
}