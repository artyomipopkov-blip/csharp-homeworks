using System;

namespace HW04_Математические_формулы_методы
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите x: ");
            double x = double.Parse(Console.ReadLine());

            double y = GetValue(x);

            Console.WriteLine($"y = {y:F3}");
        }

        static double GetValue(double x)
        {
            double square = x * x;
            double inner = square + 1;
            double middle = square + 1 / inner;
            double outer = square + 1 / middle;

            return 1 / outer;
        }
    }
}
