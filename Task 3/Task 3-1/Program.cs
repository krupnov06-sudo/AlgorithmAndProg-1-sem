using System;

namespace Task_3_1
{
    /// <summary>Коды завершения программы.</summary>
    internal enum ErrorCode
    {
        /// <summary>Программа завершилась успешно.</summary>
        Success = 0,

        /// <summary>Ввод закончился до получения всех данных.</summary>
        EndOfInput = 1
    }

    /// <summary>
    /// Выводит таблицу значений функции варианта 8.
    /// </summary>
    internal static class Program
    {
        private const int XColumnWidth = 12;
        private const int YColumnWidth = 16;

        /// <summary>
        /// Запрашивает границы отрезка и шаг, затем выводит таблицу.
        /// </summary>
        private static void Main()
        {
            double left = GetNumber("Введите левую границу: ");
            double right = GetRightBoundary(left);
            double step = GetPositiveNumber("Введите шаг: ");
            PrintTable(left, right, step);
        }

        /// <summary>
        /// Запрашивает число и повторяет ввод при ошибке.
        /// </summary>
        /// <param name="message">Подсказка для пользователя.</param>
        /// <returns>Введённое число.</returns>
        private static double GetNumber(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    Exit("Ввод завершён до получения всех данных.", ErrorCode.EndOfInput);
                }

                if (double.TryParse(input, out double number) && double.IsFinite(number))
                {
                    return number;
                }

                Console.WriteLine("Ошибка. Введите конечное число.");
            }
        }

        /// <summary>Выводит сообщение и завершает программу с указанным кодом.</summary>
        /// <param name="message">Сообщение для пользователя.</param>
        /// <param name="errorCode">Код завершения.</param>
        private static void Exit(string message, ErrorCode errorCode)
        {
            Console.WriteLine(message);
            Environment.Exit((int)errorCode);
        }

        /// <summary>
        /// Запрашивает положительное число.
        /// </summary>
        /// <param name="message">Подсказка для пользователя.</param>
        /// <returns>Число больше нуля.</returns>
        private static double GetPositiveNumber(string message)
        {
            while (true)
            {
                double number = GetNumber(message);
                if (number > 0)
                {
                    return number;
                }

                Console.WriteLine("Число должно быть больше нуля.");
            }
        }

        /// <summary>
        /// Запрашивает правую границу отрезка.
        /// </summary>
        /// <param name="left">Левая граница.</param>
        /// <returns>Правая граница, превышающая левую.</returns>
        private static double GetRightBoundary(double left)
        {
            while (true)
            {
                double right = GetNumber("Введите правую границу: ");
                if (CheckRange(left, right))
                {
                    return right;
                }

                Console.WriteLine("Правая граница должна быть больше левой.");
            }
        }

        /// <summary>
        /// Проверяет порядок границ отрезка.
        /// </summary>
        /// <param name="left">Левая граница.</param>
        /// <param name="right">Правая граница.</param>
        /// <returns>true, если левая граница меньше правой.</returns>
        private static bool CheckRange(double left, double right)
        {
            return left < right;
        }

        /// <summary>
        /// Перебирает точки отрезка и выводит таблицу.
        /// </summary>
        /// <param name="left">Левая граница.</param>
        /// <param name="right">Правая граница.</param>
        /// <param name="step">Положительный шаг.</param>
        private static void PrintTable(double left, double right, double step)
        {
            Console.WriteLine("Таблица значений функции");
            Console.WriteLine($"{"x",XColumnWidth} | {"y",YColumnWidth}");

            double x = left;
            while (x <= right)
            {
                PrintRow(x);
                double nextX = x + step;
                if (nextX <= x)
                {
                    Console.WriteLine("Шаг слишком мал для изменения x.");
                    break;
                }

                x = nextX;
            }
        }

        /// <summary>
        /// Выводит одну строку таблицы.
        /// </summary>
        /// <param name="x">Аргумент функции.</param>
        private static void PrintRow(double x)
        {
            const double a = 1;
            const double b = 2;
            const double c = 3;

            if (IsExist(x, c))
            {
                Console.WriteLine($"{x,XColumnWidth:G6} | {GetResult(x, a, b, c),YColumnWidth:G8}");
            }
            else
            {
                Console.WriteLine($"{x,XColumnWidth:G6} | {"Нет значения",YColumnWidth}");
            }
        }

        /// <summary>
        /// Проверяет, допустим ли корень в формуле.
        /// </summary>
        /// <param name="x">Аргумент функции.</param>
        /// <param name="c">Параметр подкоренного выражения.</param>
        /// <returns>true, если подкоренное выражение неотрицательно.</returns>
        private static bool IsExist(double x, double c)
        {
            return Math.Abs(x) >= c;
        }

        /// <summary>
        /// Вычисляет значение функции варианта 8.
        /// </summary>
        /// <param name="x">Аргумент из области определения функции.</param>
        /// <param name="a">Коэффициент при кубе аргумента.</param>
        /// <param name="b">Коэффициент при корне.</param>
        /// <param name="c">Параметр корня и логарифмического слагаемого.</param>
        /// <returns>Значение функции в заданной точке.</returns>
        private static double GetResult(double x, double a, double b, double c)
        {
            return a * x * x * x * Math.Sin(x)
                + b * Math.Sqrt(Math.Abs(x) - c)
                + (2.0 / 5.0) * c * Math.Log(x * x + 1);
        }
    }
}
