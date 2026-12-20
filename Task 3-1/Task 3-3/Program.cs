using System;
using System.Numerics;

namespace Task_3_3
{
    /// <summary>
    /// Вычисляет факториал неотрицательного целого числа.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            int n;

            if (!TryGetNumber(out n))
            {
                return;
            }

            BigInteger factorial = GetFactorial(n);

            Console.WriteLine($"{n}! = {factorial}");
        }

        /// <summary>
        /// Запрашивает число и проверяет, что оно целое и неотрицательное.
        /// </summary>
        /// <param name="n">Число, введённое пользователем.</param>
        /// <returns>true, если число введено верно, иначе false.</returns>
        static bool TryGetNumber(out int n)
        {
            Console.Write("Введите неотрицательное целое число n: ");
            string input = Console.ReadLine() ?? string.Empty;

            if (!int.TryParse(input, out n) || n < 0)
            {
                Console.WriteLine($"Ошибка. Допустимы целые числа от 0 до {int.MaxValue}.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Вычисляет факториал числа. Факториал нуля равен единице.
        /// </summary>
        /// <param name="n">Неотрицательное целое число.</param>
        /// <returns>Факториал числа n.</returns>
        static BigInteger GetFactorial(int n)
        {
            BigInteger factorial = 1;

            for (long factor = 2; factor <= n; factor++)
            {
                factorial *= factor;
            }

            return factorial;
        }
    }
}