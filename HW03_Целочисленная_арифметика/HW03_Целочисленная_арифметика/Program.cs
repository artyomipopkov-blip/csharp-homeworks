using System;

namespace HW03_Целочисленная_арифметика
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите номер цифры k: ");
            int k = int.Parse(Console.ReadLine());

            int digit = GetDigit(k);

            Console.WriteLine($"Цифра на {k}-м месте: {digit}");
        }

        static int GetDigit(int k)
        {
            int index = k - 1;
            int number = 101 + index / 3;
            int digitPosition = index % 3;

            int digit = 0;

            switch (digitPosition)
            {
                case 0:
                    digit = number / 100;
                    break;
                case 1:
                    digit = number / 10 % 10;
                    break;
                case 2:
                    digit = number % 10;
                    break;
            }

            return digit;
        }
    }
}
