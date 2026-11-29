namespace LINQ_Lecture
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var numbers = new List<int> { 1, 2, 4, 5, 10, 14, 25, 36, 18 };

            // to convert from (general interface) IEnumerable -> Generic List
            //but if i want to do foreach or any thing support IEnumerable
            //  it`s not nessesary to convert it
            //List<int>res= numbers.Where(x => x > 10 && x < 36).ToList();

            //List<int> result = Where(numbers, x => x > 10);

            //Console.WriteLine("Numbers Greater than 10: ");
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //} 

            IntExamples();
            StringExamples();
            ObjectExample();

        }

        private static void IntExamples()
        {
            var numbers = new List<int> { 1, 3, 5, 7, 15, 8, 9, 10, 11, 12, 13, 17 };

            var query = from num in numbers
                        where num % 2 != 0
                        select num;

            var linq = numbers.Where(num => num % 2 != 0);
            foreach (var item in linq)
            {
                Console.WriteLine(item);
            }
        }

        private static void StringExamples()
        {
            var words = new List<string> { "Ali", "Omar", "Ahmed", "Zin", "Naser", "Mohamed" };

            var query = from word in words
                        where word.Length > 3
                        select word;



            var linq = words.Where(word => word.Length < 4);
            foreach (var item in linq)
            {
                Console.WriteLine(item);
            }
        }

        private static void ObjectExample()
        {
            List<Product> products = new()
            {
                new Product {Id = 1, Name="UltraBook" , Quantity=1,Description= "good"},
                new Product {Id = 2, Name="UltraBook" , Quantity=1,Description= "good"},
                new Product {Id = 3, Name="UltraBook" , Quantity=1,Description= "good"},
                new Product {Id = 4, Name="UltraBook" , Quantity=1,Description= "good"},

            };
            var query = from product in products
                        where product.Id == 1
                        select product;



            var linq = products.Where(product=>product.Id==1);
            foreach (var item in linq)
            {
                Console.WriteLine(item);
            }
        }

        //static List<T> Where<T>(List<T>numbers, Predicate<T> filter)
        //{
        //    var result = new List<T>();
        //    foreach (T item in numbers)
        //    {
        //        if (filter(item))
        //            result.Add(item);
        //    }
        //    return result;  
        //}

    }
}
