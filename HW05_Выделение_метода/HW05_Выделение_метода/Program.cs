using System;

namespace HW05_Выделение_метода
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double x = GetTerm(2, 3, 5) + GetTerm(3, 4, 7) + GetTerm(5, 6, 11);

            Console.WriteLine($"x = {x:F3}");
        }

        static double GetTerm(double sinAngle, double cosAngle, double numberUnderRoot)
        {
            return (Math.Sin(sinAngle) - Math.Cos(cosAngle)) / Math.Sqrt(numberUnderRoot);
        }
    }
}
