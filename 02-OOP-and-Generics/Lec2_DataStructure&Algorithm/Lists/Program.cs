
using System.Collections;
namespace Lists
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[3] { 2, 4, 6 };
            //initializatoin
            ArrayList mylist = new ArrayList(15);
            Console.WriteLine(mylist.Capacity);
            // Adding items O(1)
            mylist.Add(3);
            mylist.Add("dfd");
            mylist.Add(25.2);
            //Adding at end of arraylist O(1)
            mylist.AddRange(numbers);

            //O(n) shifiting operation
            mylist.Insert(1, 15);

            // Access by index O(1)
            Console.WriteLine(mylist[1]);
            
            // loop for all items O(n)
             
            foreach (var item in mylist)
            {
                Console.WriteLine(item);
            }
            // remove items

            mylist.Remove(mylist[1]);
            Console.WriteLine("--------------mylist aftr removing------");
            for (int i = 0; i < mylist.Count; i++)
            {
                Console.WriteLine(mylist[i]);
            }

            // search for item
            //if list is sorted-> O(log n), else O(n)
            for (int i = 0; i < mylist.Count; i++)
            {
                if (Convert.ToInt32(mylist[i]) ==3)
                Console.WriteLine("----------- item found ---------------");
            }
            // clear list
            mylist.Clear();
        }
    }
}
