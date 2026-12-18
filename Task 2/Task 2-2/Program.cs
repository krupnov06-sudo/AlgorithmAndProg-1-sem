using System;

namespace Task_2_2
{
    /// <summary>
    /// Виды скидок на покупку.
    /// </summary>
    internal enum DiscountType
    {
        /// <summary>
        /// Скидка не предоставляется при сумме покупки меньше 1000 рублей.
        /// </summary>
        NoDiscount,
        /// <summary>
        /// Скидка 5 % при сумме от 1000 до 5000 рублей включительно.
        /// </summary>
        FivePercent,
        /// <summary>
        /// Скидка 10 % при сумме покупки больше 5000 рублей.
        /// </summary>
        TenPercent
    }

    /// <summary>
    /// Программа для расчёта стоимости покупки с учётом скидки.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            decimal purchaseAmount = GetPurchaseAmount(
                "Введите сумму покупки: ");

            DiscountType discountType =
                GetDiscountType(purchaseAmount);

            decimal discountPercent =
                GetDiscountPercent(discountType);

            decimal totalAmount =
                GetTotalAmount(purchaseAmount, discountPercent);

            PrintResult(
                purchaseAmount,
                discountPercent,
                totalAmount);
        }

        /// <summary>
        /// Запрашивает сумму покупки до ввода неотрицательного числа.
        /// </summary>
        /// <param name="message">Сообщение для пользователя.</param>
        /// <returns>Сумма покупки в рублях.</returns>
        static decimal GetPurchaseAmount(string message)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine() ?? string.Empty;

                decimal purchaseAmount;

                if (decimal.TryParse(input, out purchaseAmount))
                {
                    if (purchaseAmount >= 0)
                    {
                        return purchaseAmount;
                    }
                    else
                    {
                        Console.WriteLine(
                            "Ошибка. Сумма не может быть отрицательной.");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка. Введите число.");
                }
            }
        }

        /// <summary>
        /// Определяет вид скидки по сумме покупки.
        /// </summary>
        /// <param name="purchaseAmount">Сумма покупки в рублях.</param>
        /// <returns>Вид скидки.</returns>
        static DiscountType GetDiscountType(decimal purchaseAmount)
        {
            if (purchaseAmount < 1000)
            {
                return DiscountType.NoDiscount;
            }
            else if (purchaseAmount <= 5000)
            {
                return DiscountType.FivePercent;
            }
            else
            {
                return DiscountType.TenPercent;
            }
        }

        /// <summary>
        /// Определяет размер скидки в процентах.
        /// </summary>
        /// <param name="discountType">Вид скидки.</param>
        /// <returns>Процент скидки.</returns>
        static decimal GetDiscountPercent(DiscountType discountType)
        {
            switch (discountType)
            {
                case DiscountType.NoDiscount:
                    return 0;

                case DiscountType.FivePercent:
                    return 5;

                case DiscountType.TenPercent:
                    return 10;

                default:
                    return 0;
            }
        }

        /// <summary>
        /// Вычисляет сумму к оплате с учётом скидки.
        /// </summary>
        /// <param name="purchaseAmount">Сумма покупки до скидки в рублях.</param>
        /// <param name="discountPercent">Процент скидки.</param>
        /// <returns>Сумма к оплате в рублях.</returns>
        static decimal GetTotalAmount(
            decimal purchaseAmount,
            decimal discountPercent)
        {
            decimal discountAmount =
                purchaseAmount * (discountPercent / 100);

            return purchaseAmount - discountAmount;
        }

        /// <summary>
        /// Выводит сумму покупки, процент скидки и сумму к оплате.
        /// </summary>
        /// <param name="purchaseAmount">Сумма покупки до скидки в рублях.</param>
        /// <param name="discountPercent">Процент скидки.</param>
        /// <param name="totalAmount">Сумма к оплате в рублях.</param>
        static void PrintResult(
            decimal purchaseAmount,
            decimal discountPercent,
            decimal totalAmount)
        {
            Console.WriteLine(
                $"Сумма покупки: {purchaseAmount:F2} руб.");

            Console.WriteLine(
                $"Размер скидки: {discountPercent}%");

            Console.WriteLine(
                $"Итого к оплате: {totalAmount:F2} руб.");
        }
    }
}
