namespace StudentAverageExample
{
    internal class Program
    {
        //input
        static void ReadGrades(out double g1, out double g2, out double g3)
        {
            Console.WriteLine("enter Subject grade #1: ");
            g1 = double .Parse(Console.ReadLine());
            Console.WriteLine("enter Subject grade #2: ");
            g2 = double.Parse(Console.ReadLine());
            Console.WriteLine("enter Subject grade #2: ");
            g3 = double.Parse(Console.ReadLine());
        }
        //BusinessLogic
        static double CalculateAverage(double grade1, double grade2, double grade3)
        {
            return (grade1+grade2 + grade3)/3;
        }
        
        //output
        static void PrintMessage(double avr)
        {
            if  (avr >= 50)
                Console.WriteLine("Pass.....");
            else 
                Console.WriteLine("Fail.....");
        }
        
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome in AverageGrade App");
            double grade1,grade2, grade3;
            
            ReadGrades(out  grade1, out grade2, out grade3);
            
            double dAverage = CalculateAverage(grade1 , grade2, grade3);
            PrintMessage(dAverage);
        }
    }
}
