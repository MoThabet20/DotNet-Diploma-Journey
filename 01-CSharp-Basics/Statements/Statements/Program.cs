namespace Statements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            //Relational();
            //string s = Console.ReadLine();
            //Console.WriteLine($"Hello, {s}");
            //string mes = "Hello";
            //mes += ",World";
            //Console.WriteLine(mes);

            int num1 = int.Parse(Console.ReadLine());
            long d = long.Parse(Console.ReadLine());
        }
        
        static void Relational()
        {
            Console.WriteLine("Enter the first number: ");
            int nFirstValue =int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the second number: ");
            int nSecondValue = int.Parse(Console.ReadLine());

            bool bResult = true;

            bResult = nFirstValue > nSecondValue;
            Console.WriteLine(" > "+bResult);

            bResult = nFirstValue < nSecondValue;
            Console.WriteLine(" < " + bResult);

            bResult = nFirstValue == nSecondValue;
            Console.WriteLine(" == " + bResult);

            bResult = nFirstValue >= nSecondValue;
            Console.WriteLine(" >= " + bResult);

            bResult = nFirstValue <= nSecondValue;
            Console.WriteLine(" <= " + bResult);
        }
         
        static void Operators()
        {

        }

        static void LogicalWithRelational()
        {
            Console.WriteLine("Enter the first number: ");
            int nFirstValue = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the second number: ");
            int nSecondValue = int.Parse(Console.ReadLine());

            bool bValue1 = false;
            bool bValue2 = true;
            bool bValue3 = true;
            bool bResult = true;  
        }
        static void MiscellaneousOperators()
        {

        }

    }
}