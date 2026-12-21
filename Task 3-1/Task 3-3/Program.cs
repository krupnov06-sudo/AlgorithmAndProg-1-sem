using System;
using System.Numerics;

namespace Task_3_3
{
    /// <summary>
    /// Вычисляет факториал неотрицательного целого числа.
    /// </summary>
    internal static class Program
    {
        private const int MaxNumber = 1000;

        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        private static void Main()
        {
            if (!TryGetNumber(out int n))
            {
                return;
            }

            BigInteger factorial = GetFactorial(n);

            Console.WriteLine($"{n}! = {factorial}");
        }

        /// <summary>
        /// Запрашивает число и проверяет, что оно целое и входит в допустимый диапазон.
        /// </summary>
        /// <param name="n">Число, введённое пользователем.</param>
        /// <returns>true, если число введено верно, иначе false.</returns>
        private static bool TryGetNumber(out int n)
        {
            Console.Write($"Введите целое число n от 0 до {MaxNumber}: ");
            string input = Console.ReadLine() ?? string.Empty;

            if (!int.TryParse(input, out n) || n < 0 || n > MaxNumber)
            {
                Console.WriteLine($"Ошибка. Допустимы целые числа от 0 до {MaxNumber}.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Вычисляет факториал числа. Факториал нуля равен единице.
        /// </summary>
        /// <param name="n">Неотрицательное целое число.</param>
        /// <returns>Факториал числа n.</returns>
        private static BigInteger GetFactorial(int n)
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