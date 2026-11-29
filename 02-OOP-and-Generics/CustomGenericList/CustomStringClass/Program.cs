namespace CustomStringClass
{
    internal class Program
    {
        public static void MainBasicStructureString()
        {
            // char[] chars = new char[] { 'H', 'e', 'l', 'l', 'o' };
            CustomStringClass customString = new CustomStringClass("Hello");
            Console.WriteLine(customString.ToString());
            Console.WriteLine(customString[0]);
            Console.WriteLine(customString.ToString());
            Console.WriteLine(customString[1]);
            Console.WriteLine(customString.Length);
        }

        public static void Indexing()
        {
            CustomStringClass mystr = new CustomStringClass("banana");
            Console.WriteLine(mystr.IndexOf('a'));
            Console.WriteLine(mystr.IndexOf('a'));
            Console.WriteLine(mystr.IndexOf('z'));

        }

        public static void StringModifications()
        {
            CustomStringClass mystr = new CustomStringClass("I love cat catology and dog dsf ");
            Console.WriteLine(mystr.Substring(2, 6));
            Console.WriteLine(mystr.Replace('a', '@'));
            Console.WriteLine(mystr.Replace("cat", "dog"));
            Console.WriteLine(mystr.Reverse());
            var parts = mystr.Split(',');
            foreach (var part in parts)
            {
                Console.WriteLine(part);
            }
            Console.WriteLine(mystr.RemoveSpaces());

        }

        public static void OperatorOverloadingAndConvertion()
        {
            CustomStringClass mystr1 = new CustomStringClass("I love egypt ");
            CustomStringClass mystr2 = new CustomStringClass("I love mama ");

            var result = mystr1 + mystr2;
            Console.WriteLine(result);
            var result2 = mystr2 + ", Baba";
            Console.WriteLine(result2);
            var result3 = " " + mystr1;
            mystr1 = "Alie";

        }

        public static void StringComparison()
        {
            //var mystr1 = new CustomStringClass("apple");
            //var mystr2 = new CustomStringClass("banana");
            //var mystr3 = new CustomStringClass("apple");
            //Console.WriteLine(mystr1.ComapareTo(mystr2));
            //Console.WriteLine(mystr2.ComapareTo(mystr1));
            //Console.WriteLine(mystr1.ComapareTo(mystr3));
            //bool isEqual = mystr1==mystr2;
            //Console.WriteLine(isEqual);
            //var items = new CustomStringClass[]
            //{
            //    new CustomStringClass("Ali"),
            //    new CustomStringClass("Ahmed"),
            //    new CustomStringClass("Salma")
            //};

            //var joined = CustomStringClass.Join('|', items);
            //Console.WriteLine(joined);
        }
        public static void StringSearch()
        {

            var mystr1 = new CustomStringClass("Welocme to the Itlegend paltform");
            //Console.WriteLine(mystr1.StartWith("file"));
            //Console.WriteLine(mystr1.EndWith(".doc"));
            //Console.WriteLine(mystr1.EndWith(".txt"));
            // Console.WriteLine(mystr1.Contains("C#"));
            //Console.WriteLine(mystr1.Contains("Java"));
            var words = mystr1.GetWords();
            foreach (var item in words)
            {
                Console.WriteLine(item);
            }
        }

        public static void AdvancedModification()
        {
            var mystr1 = new CustomStringClass("banana");
            //Console.WriteLine(mystr1.Insert(1,"++"));
            //Console.WriteLine(mystr1.Remove(5,3));
            //var parts = mystr1.SplitByLength(3);
            // foreach (var item in parts)
            // {
            //     Console.WriteLine(item);
            // }
            //Console.WriteLine(mystr1.ToTitleCase());
            //var lines = mystr1.SplitLines();
            //foreach (var item in lines)
            //{
            //    Console.WriteLine(item);
            //}
            Console.WriteLine(mystr1.CountOccurences('a'));
        }

        static void Main(string[] args)
        {
            //MainBasicStructureString();
            //Indexing();
            //StringModifications();
            //OperatorOverloadingAndConvertion();
            //StringComparison();
            AdvancedModification();

        }
    }
}
