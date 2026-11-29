using System;
namespace Day1
{
    internal class Program
    {
      static  void Swap(ref int first,  ref int second)
        {
            int temp = first;
            first = second;
            second = temp;
        }
        static int Divide (int nem,int den,out int rem)
        {
            rem = nem % den;
            return nem / den;
        }

        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            /*int x=default;
            bool flag=false;*/
            //int x = 123;
            float y = 5.8f;
            decimal f = 12.3m;
            //Console.WriteLine($"X= {x} \t Y= {y}");
            /*string str = Console.ReadLine();
            int a = int.Parse(str);
            Console.WriteLine(a);9*/

            // int a = 10, b = 6;
            /*Swap(ref a,ref b);
            Console.WriteLine($"A = {a} \t B = {b} ");
            */

            /*int rem;
           int Result= Divide(a, b, out rem);
            */
            /*string str = Console.ReadLine();
            int a;
            if(int.TryParse(str,out a))
            {
                Console.WriteLine(a);
            }
            */
           /* string x = Console.ReadLine();
            Console.WriteLine($"Hello, {x}");
           */










        }
    }
}
 