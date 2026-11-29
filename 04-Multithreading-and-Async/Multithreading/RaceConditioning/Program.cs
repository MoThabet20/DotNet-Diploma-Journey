namespace RaceConditioning
{
    public class Counter
    {
        private int Count = 0;
        private readonly object lockObject = new object();

        public void Increamenent()
        {
            lock (lockObject)
             {
                //exxecuted by one thread
                for (int i = 0; i < 100; i++)
                    Count++;

                    Console.WriteLine($"Count : {Count}");
                
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Counter counter = new Counter();
            Thread t1 = new Thread(counter.Increamenent);
            Thread t2 = new Thread(counter.Increamenent);

            t1.Start();
            t2.Start();
        }
    }
}  
