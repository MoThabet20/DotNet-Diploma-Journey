namespace Queue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Queue 
            //List<string> list = new List<string>();
            //list.Add("Amal");
            //list.Add("Hanaa");
            //list.Add("Mervat");
            //list.Add("Naglaa");
            //list.Add("Doaa");
            //Queue<string> queue = new Queue<string>(list);

            ////add items
            //queue.Enqueue("Saad");
            ////access the top
            //string lastitem=queue.Dequeue(); //remove it from the queue
            //string lastItemPeek = queue.Peek(); //access it without remove it 
            ////remove items
            //queue.Dequeue();
            ////search for item
            //foreach (var item in queue)
            //{
            //    if (item=="Doaa")
            //        Console.WriteLine("Item founded");
            //}
            ////clear item
            //queue.Clear();
            #endregion

            #region Printer Example
            //char choice = '\0';
            //Queue<string> words = new Queue<string>();
            //while (true)
            //{
            //    Console.WriteLine("Enter your choice: 1-P for print   2-x for Exit");
            //    bool isValid = char.TryParse(Console.ReadLine(), out choice);
            //    if (choice=='p'|| choice == 'P')
            //    {
            //        Console.WriteLine("Please, Enter the file name");
            //        string fileName = Console.ReadLine();
            //        words.Enqueue(fileName);
            //        Console.WriteLine(fileName);
            //    }
            //    else if (choice == 'x' || choice == 'X')
            //    {
            //        break;
            //    }
            //}
            //foreach (var item in words)
            //{
            //    Console.WriteLine(item );
            //}
            #endregion
        }

    }
}
