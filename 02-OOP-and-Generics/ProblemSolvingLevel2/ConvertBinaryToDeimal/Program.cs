namespace ConvertBinaryToDeimal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Enter the binary number: ");
            Console.WriteLine(ConvertBinToDecimal(Console.ReadLine()));
        }

        static double ConvertBinToDecimal(string value) 
        {
            double deciamlValue = 0;
            int nBaseBinary = 0;
            for (int i = value.Length-1; i >=0 ; i--)
            {
                if (value[i] == '0')
                {
                    nBaseBinary++;
                    continue;
                }
                deciamlValue += Power(2, nBaseBinary);
                nBaseBinary++;
            }
            return deciamlValue;
        }

        static double Power(double baseValue, double powerValue)
        {
            if (powerValue == 0)
                return 1;
            double dResult = 1;
            for (int i = 1; i <= powerValue; i++)
            {
                dResult *= baseValue;
            }
            return dResult;

        }
    }
}
