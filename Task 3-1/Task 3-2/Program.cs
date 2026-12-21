using System;
using System.Numerics;

namespace Task_3_2
{
    /// <summary>
    /// Вычисляет сумму положительных чисел, введённых до третьего отрицательного числа.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        private static void Main()
        {
            Console.WriteLine("Вводите целые числа. Ввод завершится после третьего отрицательного числа.");

            if (TryGetPositiveSum(out BigInteger positiveSum))
            {
                Console.WriteLine($"Сумма положительных чисел = {positiveSum}");
            }
        }

        /// <summary>
        /// Считывает числа до третьего отрицательного и суммирует положительные.
        /// </summary>
        /// <param name="positiveSum">Сумма введённых положительных чисел.</param>
        /// <returns>true, если ввод завершён успешно, иначе false.</returns>
        private static bool TryGetPositiveSum(out BigInteger positiveSum)
        {
            const int negativeLimit = 3;

            int negativeCount = 0;
            positiveSum = 0;

            do
            {
                if (!TryReadNumber(out int number))
                {
                    return false;
                }

                if (number < 0)
                {
                    negativeCount++;
                }
                else if (number > 0)
                {
                    positiveSum += number;
                }
            }
            while (negativeCount < negativeLimit);

            return true;
        }

        /// <summary>
        /// Запрашивает одно целое число и сообщает об ошибке ввода.
        /// </summary>
        /// <param name="number">Введённое число при успешном чтении.</param>
        /// <returns>true, если удалось прочитать целое число, иначе false.</returns>
        private static bool TryReadNumber(out int number)
        {
            Console.Write("Введите целое число: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out number))
            {
                return true;
            }

            Console.WriteLine($"Ошибка. Введите целое число от {int.MinValue} до {int.MaxValue}.");
            return false;
        }
    }
}