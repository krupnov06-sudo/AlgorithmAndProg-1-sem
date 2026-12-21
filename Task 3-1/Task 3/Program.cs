using System;
using System.Collections.Generic;

namespace Task_3
{
    /// <summary>
    /// Вычисляет значения функции на заданном отрезке и выводит таблицу.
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
            if (!TryReadNumber("Введите левую границу отрезка: ", out double left))
            {
                return;
            }

            double right;
            do
            {
                if (!TryReadNumber("Введите правую границу отрезка: ", out right))
                {
                    return;
                }

                if (right <= left)
                {
                    Console.WriteLine("Правая граница должна быть больше левой.");
                }
            }
            while (right <= left);

            double step;
            do
            {
                if (!TryReadNumber("Введите шаг: ", out step))
                {
                    return;
                }

                if (step <= 0)
                {
                    Console.WriteLine("Шаг должен быть больше нуля.");
                }
            }
            while (step <= 0);

            PrintTable(GetArguments(left, right, step));
        }

        /// <summary>
        /// Запрашивает число и повторяет запрос при ошибке ввода.
        /// </summary>
        /// <param name="message">Сообщение для пользователя.</param>
        /// <param name="number">Введённое число при успешном чтении.</param>
        /// <returns>true, если число прочитано, или false при конце ввода.</returns>
        private static bool TryReadNumber(string message, out double number)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    number = 0;
                    Console.WriteLine("Ввод завершён.");
                    return false;
                }

                if (double.TryParse(input, out number) && double.IsFinite(number))
                {
                    return true;
                }

                Console.WriteLine("Ошибка. Введите конечное число.");
            }
        }

        /// <summary>
        /// Перечисляет точки отрезка с заданным шагом.
        /// </summary>
        /// <param name="left">Левая граница отрезка.</param>
        /// <param name="right">Правая граница отрезка.</param>
        /// <param name="step">Положительный шаг.</param>
        /// <returns>Последовательность аргументов функции.</returns>
        private static IEnumerable<double> GetArguments(double left, double right, double step)
        {
            double x = left;
            for (long index = 1; x <= right; index++)
            {
                yield return x;
                if (x == right)
                {
                    yield break;
                }

                double nextX = Math.FusedMultiplyAdd(index, step, left);
                if (nextX <= x)
                {
                    yield break;
                }

                x = nextX;
            }
        }

        /// <summary>
        /// Выводит заголовок таблицы и строку для каждого аргумента.
        /// </summary>
        /// <param name="arguments">Аргументы функции.</param>
        private static void PrintTable(IEnumerable<double> arguments)
        {
            Console.WriteLine("Таблица значений функции");
            Console.WriteLine($"{"x",XColumnWidth} | {"y",YColumnWidth}");

            foreach (double x in arguments)
            {
                double? y = GetValue(x);
                string result = y.HasValue ? y.Value.ToString("F4") : "Нет значения";
                Console.WriteLine($"{x,XColumnWidth} | {result,YColumnWidth}");
            }
        }

        /// <summary>
        /// Вычисляет значение функции для варианта 8.
        /// </summary>
        /// <param name="x">Значение аргумента.</param>
        /// <returns>
        /// Значение функции или null, если подкоренное выражение отрицательно.
        /// </returns>
        private static double? GetValue(double x)
        {
            const double a = 1;
            const double b = 2;
            const double c = 3;

            double rootExpression = Math.Abs(x) - c;

            if (rootExpression < 0)
            {
                return null;
            }

            return a * x * x * x * Math.Sin(x)
                + b * Math.Sqrt(rootExpression)
                + (2.0 / 5.0) * c * Math.Log(x * x + 1);
        }
    }
}
