namespace HashSet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Intialization
            HashSet<string> set = new HashSet<string>();

            //Add items
            set.Add("Salma");
            set.Add("Omar");
            //remove items
            //search for item
            foreach (var item in set)
            {
                if(item=="Salma")
                    Console.WriteLine("");
            }
            //clear
            set.Clear();

            string word = "this is the best developer in the developer company";
            string word2 = "the best c# course in the market ";
            set = new HashSet<string>(word2.Split(' '));
            var set2 = new HashSet<string>(word.Split(' '));
            Console.WriteLine(string.Join(" ",set2));
        }
    }
}
