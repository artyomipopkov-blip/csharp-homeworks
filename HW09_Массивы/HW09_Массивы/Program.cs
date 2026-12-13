using System;

namespace HW09_Массивы
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите первый член геометрической прогрессии p: ");
            double first = double.Parse(Console.ReadLine());
            Console.Write("Введите знаменатель прогрессии q: ");
            double ratio = double.Parse(Console.ReadLine());

            double[] progression = new double[20];
            double term = first;
            for (int i = 0; i < progression.Length; i++)
            {
                progression[i] = term;
                term = term * ratio;
            }
            Console.WriteLine("Первые 20 членов геометрической прогрессии:");
            PrintArray(progression);

            SquareElements(progression);
            Console.WriteLine("Элементы массива, возведённые в квадрат:");
            PrintArray(progression);

            double geometricMean = GetGeometricMean(progression);
            Console.WriteLine($"Среднее геометрическое элементов массива: {geometricMean:F3}");

            Console.Write("Введите число k: ");
            double factor = double.Parse(Console.ReadLine());
            double[] multiplied = MultiplyElements(progression, factor);
            Console.WriteLine($"Элементы массива, умноженные на {factor}:");
            PrintArray(multiplied);
        }

        static void PrintArray(double[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (i > 0)
                {
                    Console.Write(", ");
                }
                Console.Write(Math.Round(values[i], 3));
            }
            Console.WriteLine();
        }

        static void SquareElements(double[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = values[i] * values[i];
            }
        }

        static double GetGeometricMean(double[] values)
        {
            double product = 1;
            for (int i = 0; i < values.Length; i++)
            {
                product *= values[i];
            }
            return Math.Pow(product, 1.0 / values.Length);
        }

        static double[] MultiplyElements(double[] values, double factor)
        {
            double[] result = new double[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                result[i] = values[i] * factor;
            }
            return result;
        }
    }
}
