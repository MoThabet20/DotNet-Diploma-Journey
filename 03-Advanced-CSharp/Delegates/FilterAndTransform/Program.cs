namespace FilterAndTransform
{

    internal class Program
    {
        static void Main(string[] args)
        {
            var numbers = new List<int> { 1, 2, 3, 10, 11, 12, 13 };
            //create a new list to decalre the eleemnts after operations
            
            //create filter obj and transform obj
            Filter myFilter = new Filter();
            Transform myTransform = new Transform();
            //foreach on the orginal list 
            var newList =FilterAndTransform(numbers,myFilter.IsEven,
                myTransform.DoubleNumber);
            foreach (var item in newList)
            {
                Console.WriteLine(item);
            }
            //execute two delegates
        }

        static List<int> FilterAndTransform(List<int> numbers, Predicate<int> filter,
            Func<int, int> transform)
        {
            var list = new List<int>();
            foreach (var item in numbers)
            {
                if (!filter(item))
                    continue;
                list.Add(transform(item));
            }
            return list;
        }
    }
}
