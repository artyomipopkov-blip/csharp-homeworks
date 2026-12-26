using System;

namespace HW10_Двумерные_массивы
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задача а. Число, оканчивающееся на заданную цифру");
            Console.Write("Введите количество строк: ");
            int rows = int.Parse(Console.ReadLine());
            Console.Write("Введите количество столбцов: ");
            int columns = int.Parse(Console.ReadLine());
            int[,] array = new int[rows, columns];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write($"Введите элемент [{i}, {j}]: ");
                    array[i, j] = int.Parse(Console.ReadLine());
                }
            }
            PrintArray(array);

            Console.Write("Введите цифру: ");
            int digit = int.Parse(Console.ReadLine());
            int row;
            int column;
            if (HasNumberEndingWithDigit(array, digit, out row, out column))
            {
                Console.WriteLine($"Найдено число {array[row, column]}: строка {row}, столбец {column}");
            }
            else
            {
                Console.WriteLine("Чисел, оканчивающихся на заданную цифру, нет");
            }

            Console.WriteLine();
            Console.WriteLine("Задача б. Минимальные элементы по строкам");
            int[] minimums = GetRowMinimums(array);
            for (int i = 0; i < minimums.Length; i++)
            {
                Console.WriteLine($"Строка {i}: минимальный элемент {minimums[i]}");
            }
        }

        static bool HasNumberEndingWithDigit(int[,] array, int digit, out int foundRow, out int foundColumn)
        {
            foundRow = -1;
            foundColumn = -1;
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (Math.Abs(array[i, j]) % 10 == digit)
                    {
                        foundRow = i;
                        foundColumn = j;
                        return true;
                    }
                }
            }
            return false;
        }

        static int[] GetRowMinimums(int[,] array)
        {
            int[] minimums = new int[array.GetLength(0)];
            for (int i = 0; i < array.GetLength(0); i++)
            {
                int minimum = array[i, 0];
                for (int j = 1; j < array.GetLength(1); j++)
                {
                    if (array[i, j] < minimum)
                    {
                        minimum = array[i, j];
                    }
                }
                minimums[i] = minimum;
            }
            return minimums;
        }

        static void PrintArray(int[,] array)
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    Console.Write($"{array[i, j],4}");
                }
                Console.WriteLine();
            }
        }
    }
}
