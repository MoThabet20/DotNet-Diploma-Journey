namespace Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            //Console.WriteLine("Hello, World!");
            //Add();
            //NullablesValues();
            ////Numerics
            //System.Byte num1 = 0; // 0-->255
            //Console.WriteLine("----------------------Byte----------------");
            //Console.WriteLine(System.Byte.MaxValue);
            //Console.WriteLine(System.Byte.MinValue);

            //sbyte num2 = -128; //-128 --> 127
            //Console.WriteLine("----------------------sByte----------------");
            //Console.WriteLine(sbyte.MaxValue);
            //Console.WriteLine(sbyte.MinValue);

            //short num3 = 0;
            //Console.WriteLine("----------------------short----------------");
            //Console.WriteLine(short.MaxValue);
            //Console.WriteLine(short.MinValue);
            //Console.WriteLine();
            */

            //p1
            /*
            Console.WriteLine("Hello,Welcome to print name application");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Please, Enter your frst name");
            string sFirstName = Console.ReadLine();
            Console.WriteLine("Please, Enter your second name");
            string sSecondName = Console.ReadLine();
            Console.WriteLine(sFirstName + " " + sSecondName);
        */

            //p2 Error Handling(TryParse() , try{}catch{} )
            /*
            try 
            {
                Console.WriteLine("Welcome, to sum two numbers");
                Console.WriteLine("please, Enter the first number");
                /*not better way
                int nFirstNumber = Convert.ToInt32(Console.ReadLine());
                
                // better way
                int nFirstNumber = 0;
                nFirstNumber = Convert.ToInt32(Console.ReadLine());
            //int.TryParse(Console.ReadLine(), out nFirstNumber);
            Console.WriteLine("please, Enter the second number");
                int nSecondNumber = 0;
                int.TryParse(Console.ReadLine(), out nSecondNumber);
                Console.WriteLine(nFirstNumber + nSecondNumber);
            }
            catch (Exception ex)  
            {
                Console.WriteLine($"{ex.Message}");
            }
          */

            //p3
            Console.WriteLine("Welome to calculate the circle area");
            Console.WriteLine("PLease,Enter the reduis");
            double reduis = 0;
            bool isConverted = double.TryParse(Console.ReadLine(), out reduis);
            Console.WriteLine($"Area= {3.14*reduis*reduis}");
            }
        static void Add()
        {
            var nFirstNumber = 5;
            var nSecondNumber = 10;
            var result = nFirstNumber + nSecondNumber;
            Console.WriteLine(result);
        }

         static void NullablesValues()
        {
            int? nFirstNumber = 7;
            Nullable<int> nSecondnumber = 5;
            int? result = nFirstNumber + nSecondnumber;
            Console.WriteLine(result);
        }
    }
}
