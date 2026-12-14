namespace Gitproject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Kassa ===");

            Console.Write("Productnaam: ");
            string productName = Console.ReadLine() ?? "";

            Console.Write("Prijs per stuk: ");
            decimal pricePerItem = decimal.Parse(Console.ReadLine() ?? "");

            Console.Write("Aantal: ");
            int quantity = int.Parse(Console.ReadLine() ?? "");

            decimal subtotal = pricePerItem * quantity;
            decimal korting = 0;

            if (subtotal >= 100)
            {
                korting = subtotal * 0.10m;
            }
            else if (subtotal >= 50)
            {
                korting = subtotal * 0.05m;
            }

            decimal kortingSubtotal = subtotal - korting;
            decimal vatAmount = kortingSubtotal * 0.21m;
            decimal total = kortingSubtotal + vatAmount;

            Console.WriteLine();
            Console.WriteLine("==========================");
            Console.WriteLine("         KASSABON");
            Console.WriteLine("==========================");
            Console.WriteLine("Product: " + a);
            Console.WriteLine("Prijs per stuk: " + c.ToString("C"));
            Console.WriteLine("Aantal: " + b);
            Console.WriteLine("Subtotaal: " + d.ToString("C"));
            Console.WriteLine("Korting: " + y.ToString("C"));
            Console.WriteLine("BTW: " + c.ToString("C"));
            Console.WriteLine("--------------------------");
            Console.WriteLine("Te betalen: " + c.ToString("C"));
            Console.WriteLine("==========================");
        }
    }
}   
