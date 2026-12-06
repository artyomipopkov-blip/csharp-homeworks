using System;

namespace HW06_Строки
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите текст на русском языке:");
            string text = Console.ReadLine();
            Console.WriteLine(ToCounterStrike(text));

            string word = "коронация";
            Console.WriteLine($"Из слова «{word}» получились слова «{BuildCircusWord(word)}» и «{BuildHamWord(word)}»");
        }

        static string ToCounterStrike(string text)
        {
            string result = "";

            for (int i = 0; i < text.Length; i++)
            {
                result += TranslateSymbol(text[i]);
            }

            return result;
        }

        static string TranslateSymbol(char symbol)
        {
            switch (char.ToLower(symbol))
            {
                case 'а':
                    return "A";
                case 'б':
                    return "6";
                case 'в':
                    return "B";
                case 'г':
                    return "r";
                case 'д':
                    return "D";
                case 'е':
                case 'ё':
                    return "E";
                case 'ж':
                    return "}|{";
                case 'з':
                    return "3";
                case 'и':
                    return "u";
                case 'й':
                    return "u*";
                case 'к':
                    return "K";
                case 'л':
                    return "Jl";
                case 'м':
                    return "M";
                case 'н':
                    return "H";
                case 'о':
                    return "O";
                case 'п':
                    return "n";
                case 'р':
                    return "P";
                case 'с':
                    return "C";
                case 'т':
                    return "T";
                case 'у':
                    return "Y";
                case 'ф':
                    return "cp";
                case 'х':
                    return "X";
                case 'ц':
                    return "L|";
                case 'ч':
                    return "4";
                case 'ш':
                    return "LLI";
                case 'щ':
                    return "LLL";
                case 'ъ':
                    return "`b";
                case 'ы':
                    return "bl";
                case 'ь':
                    return "b";
                case 'э':
                    return "-)";
                case 'ю':
                    return "IO";
                case 'я':
                    return "9I";
                default:
                    return symbol.ToString();
            }
        }

        static string BuildCircusWord(string word)
        {
            return word.Substring(6, 2) + word.Substring(2, 1) + word.Substring(0, 1);
        }

        static string BuildHamWord(string word)
        {
            return word.Substring(1, 1) + word.Substring(0, 4) + word.Substring(0, 1);
        }
    }
}
