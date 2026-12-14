using System.Globalization;

namespace Gitproject
{
    internal class Program
    {
        private const decimal HighDiscountThreshold = 100m;
        private const decimal HighDiscountRate = 0.10m;
        private const decimal LowDiscountThreshold = 50m;
        private const decimal LowDiscountRate = 0.05m;
        private const decimal VatRate = 0.21m;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            CultureInfo culture = CultureInfo.CurrentCulture;

            Console.WriteLine("=== Kassa ===");

            string productName = ReadNonEmptyString("Productnaam: ");
            decimal pricePerItem = ReadPositiveDecimal("Prijs per stuk: ", culture);
            int quantity = ReadPositiveInt("Aantal: ");

            decimal subtotal = pricePerItem * quantity;
            decimal discount = CalculateDiscount(subtotal);
            decimal discountedSubtotal = subtotal - discount;
            decimal vat = discountedSubtotal * VatRate;
            decimal total = discountedSubtotal + vat;

            PrintReceipt(productName, pricePerItem, quantity, subtotal, discount, vat, total, culture);
        }

        private static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input;
                }

                Console.WriteLine("Vul een geldige productnaam in.");
            }
        }

        private static decimal ReadPositiveDecimal(string prompt, CultureInfo culture)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine()?.Trim().Replace(',', '.');

                if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value) && value >= 0)
                {
                    return value;
                }

                Console.WriteLine("Ongeldige invoer. Vul een getal van 0 of hoger in (bijv. 12.50).");
            }
        }

        private static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine()?.Trim();

                if (int.TryParse(raw, out int value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Ongeldige invoer. Vul een heel getal groter dan 0 in.");
            }
        }

        private static decimal CalculateDiscount(decimal subtotal)
        {
            if (subtotal >= HighDiscountThreshold)
            {
                return subtotal * HighDiscountRate;
            }

            if (subtotal >= LowDiscountThreshold)
            {
                return subtotal * LowDiscountRate;
            }

            return 0m;
        }

        private static void PrintReceipt(
            string productName,
            decimal pricePerItem,
            int quantity,
            decimal subtotal,
            decimal discount,
            decimal vat,
            decimal total,
            CultureInfo culture)
        {
            Console.WriteLine();
            Console.WriteLine("==========================");
            Console.WriteLine("         KASSABON");
            Console.WriteLine("==========================");
            Console.WriteLine($"Product:        {productName}");
            Console.WriteLine($"Prijs per stuk: {pricePerItem.ToString("C", culture)}");
            Console.WriteLine($"Aantal:         {quantity}");
            Console.WriteLine($"Subtotaal:      {subtotal.ToString("C", culture)}");
            Console.WriteLine($"Korting:        -{discount.ToString("C", culture)}");
            Console.WriteLine($"BTW (21%):      {vat.ToString("C", culture)}");
            Console.WriteLine("--------------------------");
            Console.WriteLine($"Te betalen:     {total.ToString("C", culture)}");
            Console.WriteLine("==========================");
        }
    }
}