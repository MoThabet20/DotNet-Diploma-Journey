using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Please Enter your firstname");
        string FirstName = Console.ReadLine();

        Console.WriteLine("Please Enter your lastname");
        string LastName = Console.ReadLine();

        //placeholder syntax to print hello with the name
        Console.WriteLine("Hello, {0} {1}", FirstName,LastName);
        
        //concatenate name with hello world and print
        Console.WriteLine("Hello, "+ FirstName + LastName);

    }
}
