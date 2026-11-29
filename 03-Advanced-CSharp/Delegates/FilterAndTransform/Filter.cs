namespace FilterAndTransform
{
    public class Filter
    {
        //public Predicate<int> filterAction { get; set; }
        public Filter()
        {
            //Console.WriteLine("Which you prefer to filter:\n1)Even Numbers\n" +
            //    "2)Greater than 10");
            //var choice = Console.ReadLine();
            //switch(choice)
            //{
            //    case "1":
            //        filterAction = IsEven;
            //        break;
            //    case "2":
            //        filterAction = GreaterThan10;
            //        break;
            //}
            // 
        }
        public bool IsEven(int x)
        {
            return x % 2 == 0;
        }

        public bool GreaterThan10(int x)
        {
            return x > 10;
        }



    }
}
