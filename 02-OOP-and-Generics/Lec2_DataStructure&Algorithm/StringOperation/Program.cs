using System.Text;

namespace StringOperation
{
    internal class Program
    {
        static bool IsVowels(char c)
        {
            string vowels = "aeiouAEUIO";
            foreach (var item in vowels)
            {
                if (item == c)
                    return true;
            }
            return false;
        }
        static string InputString(string message)
        {
            string input = Console.ReadLine();
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("retry input a valid string");
                return null;
            }
            return input;
        }
        static void PrintString(char[] str)
        {
            Console.WriteLine("items: ");
            for (int i = 0; i <str.Length; i++)
            {
                Console.Write(str[i]);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //PrintString(ReverseStrigUsingChar());

            Console.WriteLine($"the number of vowels: {CountOfVowels()}");
        }

        static char[] ReverseStrigUsingChar()
        {
            string s= InputString("Enter the string you want to reverse");
            char[] reversed = new char[s.Length];
            int count = 0;
            for (int i = reversed.Length-1;i>=0 ; i--)
            {
                reversed[i] = s[count];
                count++;
            }   
            return reversed;
        }

        static string reverseStrigUsingStringBuilder()
        {
            //if we do more concatenation operation on the string, use StringBuilder
            string input =InputString("Enter the string you want to reverse");
            StringBuilder sb = new StringBuilder();
            for (int i =input.Length;i>=0 ;i--)
            {
                sb.Append(input[i]);
            }
            return sb.ToString();
        }

        static int CountOfVowels ()
        {
            string sentance = InputString("Enter the string: ");
            if(string.IsNullOrEmpty(sentance))
                return 0;
            int count = 0;
            foreach (char item in sentance.ToLower())
            {
                if (IsVowels(item))
                    count++;
            }

            return count;
        }


    }
}
