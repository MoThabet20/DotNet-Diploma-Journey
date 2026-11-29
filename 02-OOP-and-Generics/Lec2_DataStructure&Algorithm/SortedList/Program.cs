namespace SortedList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Inializatoin
            SortedList<int,string> Tasks = new SortedList<int,string>();
            //Add items
            Tasks.Add(0, "Print a pdf");
            Tasks.Add(10, "Prepare a asp.net course");
            Tasks.Add(1, "attend meeting in room 7");
            Console.WriteLine(Tasks.Count);

            //access by key
            var item = Tasks[10];
            Console.WriteLine(item);

            //remove item
            Tasks.Remove(1);

            //search item (because its sorted ---> using binary search)
            Tasks.ContainsValue(item);
            foreach (var items in Tasks)
            {
                Console.WriteLine($"{items.Key} {items.Value}");
            }
            Tasks.GetKeyAtIndex(0);
            //clear
            Tasks.Clear();
        }
    }
}
