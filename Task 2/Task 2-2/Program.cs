using System;

namespace Task_2_2
{
    internal enum DiscountType
    {
        NoDiscount,
        FivePercent,
        TenPercent
    }

    internal static class Program
    {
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

        static decimal GetTotalAmount(
            decimal purchaseAmount,
            decimal discountPercent)
        {
            decimal discountAmount =
                purchaseAmount * (discountPercent / 100);

            return purchaseAmount - discountAmount;
        }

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
