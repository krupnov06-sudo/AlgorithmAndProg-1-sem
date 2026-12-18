using System;

namespace Task_3
{
    /// <summary>
    /// Вычисляет значения функции на заданном отрезке и выводит таблицу.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            decimal left = GetNumber("Введите левую границу отрезка: ");
            decimal right = GetNumber("Введите правую границу отрезка: ");

            while (right <= left)
            {
                Console.WriteLine("Правая граница должна быть больше левой.");
                right = GetNumber("Введите правую границу ещё раз: ");
            }

            decimal step = GetNumber("Введите шаг: ");

            while (step <= 0)
            {
                Console.WriteLine("Шаг должен быть больше нуля.");
                step = GetNumber("Введите шаг ещё раз: ");
            }

            PrintTable(left, right, step);
        }

        /// <summary>
        /// Запрашивает число с клавиатуры и проверяет ввод.
        /// </summary>
        /// <param name="message">Сообщение для пользователя.</param>
        /// <returns>Число, введённое пользователем.</returns>
        static decimal GetNumber(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? string.Empty;

                decimal number;

                if (decimal.TryParse(input, out number))
                {
                    return number;
                }

                Console.WriteLine("Ошибка. Введите число.");
            }
        }

        /// <summary>
        /// Выводит таблицу значений функции с заданным шагом.
        /// </summary>
        /// <param name="left">Левая граница отрезка.</param>
        /// <param name="right">Правая граница отрезка.</param>
        /// <param name="step">Шаг изменения аргумента.</param>
        static void PrintTable(decimal left, decimal right, decimal step)
        {
            Console.WriteLine("Таблица значений функции");
            Console.WriteLine($"{"x",12} | {"y",16}");

            decimal x = left;

            while (x <= right)
            {
                double? y = GetValue((double)x);

                if (y.HasValue)
                {
                    Console.WriteLine($"{x,12} | {y.Value,16:F4}");
                }
                else
                {
                    Console.WriteLine($"{x,12} | {"Нет значения",16}");
                }

                if (x == right || x > decimal.MaxValue - step)
                {
                    break;
                }

                decimal nextX = x + step;

                if (nextX == x)
                {
                    break;
                }

                x = nextX;
            }
        }

        /// <summary>
        /// Вычисляет значение функции для варианта 8.
        /// </summary>
        /// <param name="x">Значение аргумента.</param>
        /// <returns>
        /// Значение функции или null, если подкоренное выражение отрицательно.
        /// </returns>
        static double? GetValue(double x)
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
