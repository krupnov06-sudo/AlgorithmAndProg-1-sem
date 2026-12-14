using System;

namespace Task_2_1
{
    /// <summary>
    /// Вариант выполняемого вычисления.
    /// </summary>
    internal enum CalculationType
    {
        /// <summary>
        /// Вариант вычисления не выбран.
        /// </summary>
        None = 0,

        /// <summary>
        /// Средние арифметическое и геометрическое положительных чисел.
        /// </summary>
        PositiveNumbers = 1,

        /// <summary>
        /// Среднее арифметическое кубов и среднее геометрическое модулей.
        /// </summary>
        CubesAndModules = 2
    }

    /// <summary>
    /// Главный класс программы.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            CalculationType calculationType =
                GetCalculationType();

            bool positiveOnly =
                calculationType == CalculationType.PositiveNumbers;

            double a = GetNumber(
                "Введите первое число a: ",
                positiveOnly);

            double b = GetNumber(
                "Введите второе число b: ",
                positiveOnly);

            if (calculationType == CalculationType.PositiveNumbers)
            {
                CalculateForPositiveNumbers(a, b);
            }
            else
            {
                CalculateForCubesAndModules(a, b);
            }
        }

        /// <summary>
        /// Получает от пользователя вариант вычисления.
        /// </summary>
        /// <returns>Выбранный вариант вычисления.</returns>
        static CalculationType GetCalculationType()
        {
            while (true)
            {
                Console.WriteLine("Выберите вариант вычисления:");
                Console.WriteLine(
                    $"{(int)CalculationType.PositiveNumbers} — для положительных чисел");
                Console.WriteLine(
                    $"{(int)CalculationType.CubesAndModules} — для кубов и модулей");

                string input = Console.ReadLine() ?? string.Empty;

                int choice;

                if (int.TryParse(input, out choice) &&
                    choice != (int)CalculationType.None &&
                    Enum.IsDefined(typeof(CalculationType), choice))
                {
                    return (CalculationType)choice;
                }

                Console.WriteLine(
                    $"Ошибка. Введите {(int)CalculationType.PositiveNumbers} или {(int)CalculationType.CubesAndModules}.");
            }
        }

        /// <summary>
        /// Получает число с клавиатуры и проверяет ввод.
        /// </summary>
        /// <param name="message">Сообщение для пользователя.</param>
        /// <param name="positiveOnly">
        /// Признак необходимости положительного числа.
        /// </param>
        /// <returns>Число, введённое пользователем.</returns>
        static double GetNumber(
            string message,
            bool positiveOnly = false)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine() ?? string.Empty;

                double number;

                if (double.TryParse(input, out number) &&
                    (!positiveOnly || number > 0))
                {
                    return number;
                }

                if (positiveOnly)
                {
                    Console.WriteLine(
                        "Ошибка. Введите положительное число.");
                }
                else
                {
                    Console.WriteLine("Ошибка. Введите число.");
                }
            }
        }

        /// <summary>
        /// Выполняет вычисления для положительных чисел.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        static void CalculateForPositiveNumbers(
            double a,
            double b)
        {
            double arithmeticMean = GetArithmeticMean(a, b);
            double geometricMean = GetGeometricMean(a, b);

            PrintResult(
                "Числа положительны. Считаем для самих чисел.",
                arithmeticMean,
                geometricMean);
        }

        /// <summary>
        /// Выполняет вычисления для кубов и модулей.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        static void CalculateForCubesAndModules(
            double a,
            double b)
        {
            double cubeA = a * a * a;
            double cubeB = b * b * b;

            double absA = Math.Abs(a);
            double absB = Math.Abs(b);

            double arithmeticMean =
                GetArithmeticMean(cubeA, cubeB);

            double geometricMean =
                GetGeometricMean(absA, absB);

            PrintResult(
                "Считаем для кубов и модулей.",
                arithmeticMean,
                geometricMean);
        }

        /// <summary>
        /// Выводит результаты вычислений.
        /// </summary>
        /// <param name="resultMessage">Сообщение о выбранном варианте.</param>
        /// <param name="arithmeticMean">Среднее арифметическое.</param>
        /// <param name="geometricMean">Среднее геометрическое.</param>
        static void PrintResult(
            string resultMessage,
            double arithmeticMean,
            double geometricMean)
        {
            Console.WriteLine(resultMessage);
            Console.WriteLine(
                $"Среднее арифметическое: {arithmeticMean}");
            Console.WriteLine(
                $"Среднее геометрическое: {geometricMean}");
        }

        /// <summary>
        /// Вычисляет среднее арифметическое двух чисел.
        /// </summary>
        static double GetArithmeticMean(double x, double y)
        {
            return (x + y) / 2.0;
        }

        /// <summary>
        /// Вычисляет среднее геометрическое двух чисел.
        /// </summary>
        static double GetGeometricMean(double x, double y)
        {
            return Math.Sqrt(x * y);
        }
    }
}