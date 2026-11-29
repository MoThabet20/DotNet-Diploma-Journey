namespace StoreOffers
{
    internal class Program
    {
        static void PrintMessage(string message) 
        {
            Console.WriteLine("_____________________________");
            Console.WriteLine(message);
            Console.WriteLine("-----------------------------");
        }


        static void Main(string[] args)
        {
            PrintMessage("Welcome in our store");

            //PrintMessage("Enter the Bundle Count:");
            //int nBundelCount = Convert.ToInt32(Console.ReadLine());

            PrintMessage("Enter the T-Shirt price:");
            double dT_shirtPrice =Convert.ToDouble(Console.ReadLine());

            PrintMessage("Enter the T-Shirt count:");
            int nT_shirtCount = Convert.ToInt32(Console.ReadLine());

            CalculateBundel(dT_shirtPrice, nT_shirtCount);
        }
        static void CalculateBundel(double dTPrice,int nTCount)
        {
            double dBundelPrice = dTPrice + (dTPrice * 0.5);
            int nBundelCount = nTCount / 2;

            if (nTCount % 2 == 0)
                PrintMessage($"you get the offer, the recite: {nBundelCount * dBundelPrice}");
            else
                PrintMessage($"Thanks for your shopping, the recite: {(nBundelCount * dBundelPrice) + dTPrice}");

        }
    }
}
