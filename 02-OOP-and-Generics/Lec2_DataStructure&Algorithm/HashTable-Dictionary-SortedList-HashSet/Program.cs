namespace HashTable_Dictionary_SortedList_HashSet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Intialization
            Dictionary<string,string> dic = new Dictionary<string,string>();

            //add items
            dic.Add("Langauge", "Arabic");
            dic.Add("Theme", "Dark");
            dic.Add("Font", "Arial");
            dic.Add("Font", "Arial");


            //access by key
            //*** Must make a validation on the key before any operation
            if (dic.ContainsKey("Theme"))
            {
                Console.WriteLine(dic["Theme"]);
            }
            Console.WriteLine(dic.Count);

            //remove items
            if (dic.ContainsKey("Font"))
            {
                dic.Remove("Font");
            }
            Console.WriteLine(dic.Count);

            //search for item
            //if i use forloop or wwhileloop it not affect on the dictionary
            //because we do not use an index or the iteraton in the search
            //so, we can use for each

            foreach (var item in dic)
            {
                if(item.Key=="Langauge")
                    Console.WriteLine(item.Value);
            }
            //if i use conatiansValue to search about value
            //it is returns a boolean result true or false
            bool isFound = dic.ContainsValue("Arabic");
            var ds = dic.Keys;
            dic.e
            //clear list
            dic.Clear();


        }
    }
}
