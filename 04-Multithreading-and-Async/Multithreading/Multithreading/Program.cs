namespace Multithreading
{
    //to be more dynamic
    public class ThreadData
    {
        public int Id { get; set; }
        public int ThreadTime { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ThreadData odata;
            Console.WriteLine("Hello, World!");
            //thread1--->
            odata = new ThreadData() { Id = 1, ThreadTime = 500 };
            Thread t1 = new Thread(PrintNumbers);
            t1.Start(odata);
            t1.Join(); //wait for the first thread finish
            //thread2
            odata = new ThreadData() { Id = 2, ThreadTime = 1000 };
            Thread t2 = new Thread(PrintNumbers);
            t2.Start(odata);
            t2.Join();
            //main thread
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"in main thread counter is : {i + 1}");
                Thread.Sleep(300);
            }
        }

        static void PrintNumbers(object threadNumber)
        {
            ThreadData threadData = (ThreadData)threadNumber;
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"in thread ({threadData.Id}) counter is : {i+1}");
                Thread.Sleep(threadData.ThreadTime);
            }
        }
    }
}
