namespace PrimeNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("Enter the number:");
            int pNumber = Convert.ToInt32(Console.ReadLine());
            CheckPrimeNumber(pNumber);
        }

        static bool CheckPrimeNumber(int Number)
        {
            for (int i = 2; i*i <= Number; i++)
            {
                if (Number <=1)
                {
                    Console.WriteLine("Not Prime");
                    return false;break; }

                else if (Number % i == 0)
                {
                    Console.WriteLine("Not Prime");
                    return false; break; }  

            }
            Console.WriteLine("Prime Number");
            return true;
        }
    }
}
