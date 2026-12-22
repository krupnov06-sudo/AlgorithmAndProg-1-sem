using System;

namespace Task_3_3
{
    /// <summary>
    /// Коды завершения программы.
    /// </summary>
    internal enum ErrorCode
    {
        /// <summary>Программа завершилась успешно.</summary>
        Success = 0,

        /// <summary>Не удалось прочитать целое число.</summary>
        InvalidInput = 1,

        /// <summary>Число выходит за допустимые границы.</summary>
        OutOfRange = 2
    }

    /// <summary>
    /// Вычисляет факториал неотрицательного целого числа.
    /// </summary>
    internal static class Program
    {
        /// <summary>Наибольшее число, факториал которого помещается в long.</summary>
        private const int MaxFactorialArgument = 20;

        /// <summary>
        /// Запрашивает число, проверяет его и выводит факториал.
        /// </summary>
        private static void Main()
        {
            int n = GetInt($"Введите целое число от 0 до {MaxFactorialArgument}: ");
            CheckRange(n);
            long factorial = GetFactorial(n);
            Console.WriteLine($"{n}! = {factorial}");
        }

        /// <summary>Считывает целое число с клавиатуры.</summary>
        /// <param name="message">Подсказка для пользователя.</param>
        /// <returns>Введённое целое число.</returns>
        private static int GetInt(string message)
        {
            Console.Write(message);
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Exit(ErrorCode.InvalidInput, "Ошибка. Ожидалось целое число.");
            }

            return number;
        }

        /// <summary>Проверяет, можно ли вычислить факториал в типе long.</summary>
        /// <param name="n">Введённое число.</param>
        private static void CheckRange(int n)
        {
            if (n < 0 || n > MaxFactorialArgument)
            {
                Exit(ErrorCode.OutOfRange, $"Ошибка. Допустимы числа от 0 до {MaxFactorialArgument}.");
            }
        }

        /// <summary>Выводит сообщение об ошибке и завершает программу.</summary>
        /// <param name="code">Код ошибки.</param>
        /// <param name="message">Сообщение для пользователя.</param>
        private static void Exit(ErrorCode code, string message)
        {
            Console.WriteLine(message);
            Environment.Exit((int)code);
        }

        /// <summary>Вычисляет факториал числа. Факториал нуля равен единице.</summary>
        /// <param name="n">Целое число от 0 до 20.</param>
        /// <returns>Факториал числа n.</returns>
        private static long GetFactorial(int n)
        {
            long factorial = 1;

            for (int factor = 2; factor <= n; factor++)
            {
                factorial *= factor;
            }

            return factorial;
        }
    }
}
