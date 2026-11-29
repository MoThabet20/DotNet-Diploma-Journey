namespace Struct
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //create to a new struct and declare it in the stack
            Item item1 = new Item();
            item1.Id = 1;
            item1.Name = "Sugar";
            item1.Description = "Description";

            Console.WriteLine(item1.ToString());
            Item item2 = new Item();
            item2.Id = 2;
            item2.Name = "Oil";
            Console.WriteLine(item2.ToString());

            item2 = item1;
            item2.Id = 3;
        }
    }
}
