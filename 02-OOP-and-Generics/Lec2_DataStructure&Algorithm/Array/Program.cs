using System.Collections;
using System.Collections.Generic;
namespace Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //intialization
            int[] array = new int[] { 1, 2, 3, 4 };

            //operation (access by index) O(1)
            //Console.WriteLine(array[2]);

            //iteration O(n) unsorted search [Linear search]
            for (int i = 0; i < array.Length; i++)
            {
                //Console.WriteLine(array[i]);
            }

            //sorted search O(log n)
            int result = Array.BinarySearch(array, 6);
        }
    }
}
