namespace FibonacciSeries
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
           FibonnacciSeriress();
        }

        static void FibonnacciSeriress()
        {
            int firstNumber=0, secondNumber=1, result = 0, maxNumber=0;

            Console.WriteLine($"Enter the max number: ");
            maxNumber=Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Fibonacci Series");
            Console.WriteLine("************");
            
            Console.WriteLine(firstNumber);
            Console.WriteLine(secondNumber);
            for (int i = 2; i < maxNumber; i++)
            {
                result=firstNumber+secondNumber;
                Console.WriteLine($"{result},");
                firstNumber=secondNumber;
                secondNumber = result;

            }
            
        }
    }
}
