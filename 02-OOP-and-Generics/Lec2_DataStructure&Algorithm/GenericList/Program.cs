
using System.Collections.Generic;
namespace GenericList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Initialization
            List<string> list = new List<string>();
            Console.WriteLine(list.Capacity); //0
            //Adding items  O(1)
            list.Add("ahmed");
            Console.WriteLine(list.Capacity); // 4
            list.Add("mohamed");
            list.Add("mostafa");
            Console.WriteLine(list[2]);
            list.Insert(0, "thabet"); //O(n) -> shifiting 
            
            //Access by index
            Console.WriteLine(list[2]);

            
            //lopp for all items O(n)
            Console.WriteLine();
            foreach (var item in list)
            {
                Console.WriteLine(item+" ");
            }

            //remove items O(n) -> shifiting
            list.RemoveAt(0);

            //operation on items o(1) becauase do not need to convertion(Boxing & Unboxing)

            //search for item  sorted->O(log n), unsorted->O(n)
            foreach (var item in list)
            {
                if (item == "mohamed")
                    Console.WriteLine("-------- item is found --------");
            }

            //clear list
            list.Clear();
        }
    }
}
