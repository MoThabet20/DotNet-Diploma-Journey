namespace StoreWeekEndCount
{
    internal class Program
    {
        static void PrintMessage(string message) 
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine(message);
            Console.WriteLine("---------------------------");
        }
        static double ReadValidNumber(string message)
        {
            Console.WriteLine($"Please, Enter {message}");
            double InputNumber = 0;
            if (!double.TryParse(Console.ReadLine(), out InputNumber))
            {
                Console.WriteLine("Enter a valid number..");
                return 0;
            }
            return InputNumber;
        }

        static void Main(string[] args)
        {
            PrintMessage("Welcome in Store WeekEnd Count App");
            double customerNumber = ReadValidNumber("Customers number in the weekday:");

            double precentage = ReadValidNumber("the precentage of  increasing in customer number in the weekend:");

            PrintMessage($"The Number of customers in the weekend is: {(customerNumber* (precentage/100)) +customerNumber}");

        }
    }
}
