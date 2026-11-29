 namespace StoreProducts
{
    internal class Program
    {
        void EnterValidNumber()
        {

        }
        static double CalculateProductPrice(string product)
        {
            Console.WriteLine($"Enter the {product} price:  ");
            double dProductPrice = 0;
            if(!double.TryParse(Console.ReadLine(), out dProductPrice))
            {
                Console.WriteLine("Enter valid number");
                return 0;
            }
            return dProductPrice;
        }

        static int CalculateProductAmount(string product)
        {
            Console.WriteLine($"Enter, How much {product} you need to buy:  ");
            int dProductNumber = 0;
            if (!int.TryParse(Console.ReadLine(), out dProductNumber))
            {
                Console.WriteLine("Enter valid number");
                return 0;
            }
            return dProductNumber;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome in Store Price Calculation System");

            double BookPrice =CalculateProductPrice("Books");
            int nNumberOfBook = CalculateProductAmount("Books");

            double ElectronicPrice = CalculateProductPrice("Electronic");
            int nNumberOfElectronic = CalculateProductAmount("Electronic");

            double ClothingPrice = CalculateProductPrice("Clothing");
            int nNumberOfClothing = CalculateProductAmount("Clothing");


            Console.WriteLine($"The total price of Books,Electronics and Clothing is: " +
            $"{(nNumberOfBook* BookPrice) +(nNumberOfElectronic* ElectronicPrice) +(nNumberOfClothing* ClothingPrice)}");

        }
    }
}
