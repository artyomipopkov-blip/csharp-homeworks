using System;

namespace HW07_Логические_операции_и_выражения
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задача 7.1");
            Console.Write("Введите m: ");
            int m = int.Parse(Console.ReadLine());
            Console.Write("Введите n: ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine($"Только одно из чисел меньше двадцати: {IsOnlyOneLessThanTwenty(m, n)}");

            Console.WriteLine("Задача 7.2");
            Console.Write("Введите x: ");
            double x = double.Parse(Console.ReadLine());
            Console.Write("Введите y: ");
            double y = double.Parse(Console.ReadLine());

            if (IsInsideArea(x, y))
            {
                Console.WriteLine("Точка принадлежит области");
            }
            else
            {
                Console.WriteLine("Точка не принадлежит области");
            }

            Console.WriteLine("Задача 7.3");
            Console.Write("Введите позицию белого ферзя: ");
            string whiteInput = Console.ReadLine();
            Console.Write("Введите позицию чёрной ладьи: ");
            string blackInput = Console.ReadLine();

            int whiteColumn;
            int whiteRow;
            int blackColumn;
            int blackRow;
            bool whiteCorrect = TryDecodePosition(whiteInput, out whiteColumn, out whiteRow);
            bool blackCorrect = TryDecodePosition(blackInput, out blackColumn, out blackRow);

            if (!whiteCorrect || !blackCorrect)
            {
                Console.WriteLine("Позиция должна быть клеткой от a1 до h8");
                return;
            }

            if (whiteColumn == blackColumn && whiteRow == blackRow)
            {
                Console.WriteLine("Позиции фигур совпадают");
                return;
            }

            bool whiteIsAttacked = IsRookAttacks(blackColumn, blackRow, whiteColumn, whiteRow);
            bool blackIsAttacked = IsQueenAttacks(whiteColumn, whiteRow, blackColumn, blackRow);

            if (whiteIsAttacked)
            {
                Console.WriteLine("Белый ферзь под боем чёрной ладьи");
            }

            if (blackIsAttacked)
            {
                Console.WriteLine("Чёрная ладья под боем белого ферзя");
            }

            if (!whiteIsAttacked && !blackIsAttacked)
            {
                Console.WriteLine("Ни одна фигура не под боем");
            }
        }

        static bool IsOnlyOneLessThanTwenty(int m, int n)
        {
            return (m < 20) ^ (n < 20);
        }

        static bool IsInsideArea(double x, double y)
        {
            return y >= 1 || y <= -3;
        }

        static bool TryDecodePosition(string position, out int column, out int row)
        {
            column = 0;
            row = 0;

            if (position == null || position.Length != 2)
            {
                return false;
            }

            char letter = position[0];
            char digit = position[1];

            if (letter < 'a' || letter > 'h' || digit < '1' || digit > '8')
            {
                return false;
            }

            column = letter - 'a' + 1;
            row = digit - '0';

            return true;
        }

        static bool IsQueenAttacks(int queenColumn, int queenRow, int targetColumn, int targetRow)
        {
            return queenColumn == targetColumn
                || queenRow == targetRow
                || Math.Abs(queenColumn - targetColumn) == Math.Abs(queenRow - targetRow);
        }

        static bool IsRookAttacks(int rookColumn, int rookRow, int targetColumn, int targetRow)
        {
            return rookColumn == targetColumn || rookRow == targetRow;
        }
    }
}
