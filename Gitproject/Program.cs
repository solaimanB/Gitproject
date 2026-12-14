namespace Gitproject
{
    internal class Program
    {
        private const decimal KortingGrensHoog = 100m;
        private const decimal KortingGrensLaag = 50m;
        private const decimal KortingPercentageHoog = 0.10m;
        private const decimal KortingPercentageLaag = 0.05m;
        private const decimal BtwPercentage = 0.21m;

        static void Main(string[] args)
        {
            Console.WriteLine("=== Kassa ===");

            Console.Write("Productnaam: ");
            string productNaam = Console.ReadLine() ?? "";

            decimal prijsPerStuk = LeesGeldigePrijs("Prijs per stuk: ");
            int aantal = LeesGeldigAantal("Aantal: ");

            decimal subtotaal = BerekenSubtotaal(prijsPerStuk, aantal);
            decimal kortingBedrag = BerekenKorting(subtotaal);

            decimal subtotaalNaKorting = subtotaal - kortingBedrag;
            decimal btwBedrag = BerekenBtw(subtotaalNaKorting);
            decimal totaalBedrag = BerekenTeBetalenBedrag(subtotaalNaKorting, btwBedrag);

            ToonKassabon(productNaam, prijsPerStuk, aantal, subtotaal, kortingBedrag, btwBedrag, totaalBedrag);
        }

        static decimal LeesGeldigePrijs(string melding)
        {
            while (true)
            {
                Console.Write(melding);
                string invoer = Console.ReadLine() ?? "";

                if (decimal.TryParse(invoer, out decimal prijs) && prijs >= 0)
                {
                    return prijs;
                }

                Console.WriteLine("Ongeldige prijs. Vul een geldig getal in dat niet negatief is.");
            }
        }

        static int LeesGeldigAantal(string melding)
        {
            while (true)
            {
                Console.Write(melding);
                string invoer = Console.ReadLine() ?? "";

                if (int.TryParse(invoer, out int aantal) && aantal > 0)
                {
                    return aantal;
                }

                Console.WriteLine("Ongeldig aantal. Vul een heel getal groter dan 0 in.");
            }
        }

        static decimal BerekenSubtotaal(decimal prijsPerStuk, int aantal)
        {
            return prijsPerStuk * aantal;
        }

        static decimal BerekenKorting(decimal subtotaal)
        {
            if (subtotaal >= KortingGrensHoog)
            {
                return subtotaal * KortingPercentageHoog;
            }
            else if (subtotaal >= KortingGrensLaag)
            {
                return subtotaal * KortingPercentageLaag;
            }

            return 0;
        }

        static decimal BerekenBtw(decimal bedragNaKorting)
        {
            return bedragNaKorting * BtwPercentage;
        }

        static decimal BerekenTeBetalenBedrag(decimal bedragNaKorting, decimal btwBedrag)
        {
            return bedragNaKorting + btwBedrag;
        }

        static void ToonKassabon(
            string productNaam,
            decimal prijsPerStuk,
            int aantal,
            decimal subtotaal,
            decimal kortingBedrag,
            decimal btwBedrag,
            decimal totaalBedrag)
        {
            Console.WriteLine();
            Console.WriteLine("==========================");
            Console.WriteLine("         KASSABON");
            Console.WriteLine("==========================");
            Console.WriteLine("Product: " + productNaam);
            Console.WriteLine("Prijs per stuk: " + prijsPerStuk.ToString("C"));
            Console.WriteLine("Aantal: " + aantal);
            Console.WriteLine("Subtotaal: " + subtotaal.ToString("C"));
            Console.WriteLine("Korting: " + kortingBedrag.ToString("C"));
            Console.WriteLine("BTW: " + btwBedrag.ToString("C"));
            Console.WriteLine("--------------------------");
            Console.WriteLine("Te betalen: " + totaalBedrag.ToString("C"));
            Console.WriteLine("==========================");
        }
    }
}