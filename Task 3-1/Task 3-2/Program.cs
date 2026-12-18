using System;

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
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            Console.WriteLine("Вводите целые числа. Ввод завершится после третьего отрицательного числа.");

            long positiveSum;

            if (TryGetPositiveSum(out positiveSum))
            {
                Console.WriteLine($"Сумма положительных чисел = {positiveSum}");
            }
        }

        /// <summary>
        /// Считывает числа до третьего отрицательного и суммирует положительные.
        /// </summary>
        /// <param name="positiveSum">Сумма введённых положительных чисел.</param>
        /// <returns>true, если ввод завершён успешно, иначе false.</returns>
        static bool TryGetPositiveSum(out long positiveSum)
        {
            const int negativeLimit = 3;

            int negativeCount = 0;
            positiveSum = 0;

            do
            {
                Console.Write("Введите целое число: ");
                string input = Console.ReadLine() ?? string.Empty;

                int number;

                if (!int.TryParse(input, out number))
                {
                    Console.WriteLine($"Ошибка. Введите целое число от {int.MinValue} до {int.MaxValue}.");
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
    }
}