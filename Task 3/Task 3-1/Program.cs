using System;

namespace Task_3_1
{
    /// <summary>
    /// Выводит таблицу значений функции варианта 8.
    /// </summary>
    internal static class Program
    {
        private const double A = 1;
        private const double B = 2;
        private const double C = 3;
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
                    Console.WriteLine("Ввод завершён до получения всех данных.");
                    Environment.Exit(1);
                }

                if (double.TryParse(input, out double number) && double.IsFinite(number))
                {
                    return number;
                }

                Console.WriteLine("Ошибка. Введите конечное число.");
            }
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

                Console.WriteLine("Шаг должен быть больше нуля.");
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
            long index = 0;
            while (x <= right)
            {
                PrintRow(x);
                if (x >= right)
                {
                    break;
                }

                index++;
                double nextX = left + index * step;
                if (nextX <= x)
                {
                    Console.WriteLine("Шаг слишком мал для изменения x.");
                    break;
                }

                const double stepTolerance = 1e-12;
                if (Math.Abs(nextX - right) <= step * stepTolerance)
                {
                    nextX = right;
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
            if (IsExist(x))
            {
                Console.WriteLine($"{x,XColumnWidth:G6} | {GetResult(x),YColumnWidth:G8}");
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
        /// <returns>true, если подкоренное выражение неотрицательно.</returns>
        private static bool IsExist(double x)
        {
            return Math.Abs(x) >= C;
        }

        /// <summary>
        /// Вычисляет значение функции варианта 8.
        /// </summary>
        /// <param name="x">Аргумент из области определения функции.</param>
        /// <returns>Значение функции в заданной точке.</returns>
        private static double GetResult(double x)
        {
            return A * x * x * x * Math.Sin(x)
                + B * Math.Sqrt(Math.Abs(x) - C)
                + (2.0 / 5.0) * C * Math.Log(x * x + 1);
        }
    }
}
