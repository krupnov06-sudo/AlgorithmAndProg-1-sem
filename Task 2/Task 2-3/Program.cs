using System;

namespace Task_2_3
{
    /// <summary>
    /// Выводит значения синуса, косинуса и натурального логарифма по возрастанию.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            if (TryGetNumber("Введите x = ", out double x))
            {
                PrintResult(x);
            }
            else
            {
                Console.WriteLine("Нужно ввести конечное действительное число.");
            }
        }

        /// <summary>
        /// Считывает конечное действительное число с клавиатуры.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <param name="number">Введённое число при успешном чтении.</param>
        /// <returns>Признак успешного чтения числа.</returns>
        static bool TryGetNumber(string message, out double number)
        {
            Console.Write(message);

            return double.TryParse(Console.ReadLine(), out number)
                && double.IsFinite(number);
        }

        /// <summary>
        /// Выводит значения определённых выражений по возрастанию.
        /// </summary>
        /// <param name="x">Аргумент функций. Для синуса и косинуса задан в радианах.</param>
        static void PrintResult(double x)
        {
            double smallerValue = Math.Sin(x);
            double largerValue = Math.Cos(x);

            if (smallerValue > largerValue)
            {
                double temporaryValue = smallerValue;
                smallerValue = largerValue;
                largerValue = temporaryValue;
            }

            if (x > 0)
            {
                double logarithm = Math.Log(x);

                if (logarithm <= smallerValue)
                {
                    Console.WriteLine($"{logarithm} {smallerValue} {largerValue}");
                }
                else if (logarithm <= largerValue)
                {
                    Console.WriteLine($"{smallerValue} {logarithm} {largerValue}");
                }
                else
                {
                    Console.WriteLine($"{smallerValue} {largerValue} {logarithm}");
                }
            }
            else
            {
                Console.WriteLine("Натуральный логарифм не определён при x <= 0.");
                Console.WriteLine($"{smallerValue} {largerValue}");
            }
        }
    }
}