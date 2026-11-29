namespace Delegates
{
    internal class Program
    {
        //public delegate void Print(string message);
        static void Main(string[] args)
        {
            Action<string> myPrint;
            myPrint = PrintWelcome; //declare method to delegate
            myPrint("Welcomeeeeee.."); // delegate execution
            myPrint = WelcomeMessage;
            myPrint("Helloooooo.");
            
            //lemda expression
            myPrint = (message) => Console.WriteLine(message);
            myPrint("$$$$$$$$$");

            //annonumous method--> method without name
            myPrint = delegate (string message)
            {
                Console.WriteLine("%%%%%%%%");
                Console.WriteLine(message);
                Console.WriteLine("%%%%%%%%");
            };
            //execution
            myPrint("Mother");


        }

        static void PrintWelcome(string message)
        {
            Console.WriteLine(message);
        }

        static void WelcomeMessage(string message)
        {
            Console.WriteLine("-------------------");
            Console.WriteLine(message);
            Console.WriteLine("-------------------");
        }
    }
}
