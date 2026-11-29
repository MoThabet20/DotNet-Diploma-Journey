using System.Threading.Tasks;

namespace UseThreadPool
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            ////main thread id
            //Console.WriteLine("Main thread Id: "+ Thread.CurrentThread.ManagedThreadId);

            //for (int i = 0; i < 15; i++)
            //{
            //    ThreadPool.QueueUserWorkItem(DoWork,i);
            //}

            //Thread.Sleep(5000);
            //Thread myThread = new Thread(DoWork);
            //myThread.IsBackground = true;

            Console.WriteLine("Start");
            Console.WriteLine("fdsfsdfs");
            await Task.Delay(3000);
            Console.WriteLine("Egypt is beatiful..");
            Console.WriteLine("End");
        }

        static void DoWork(object state)
        {
            Console.WriteLine($"Running ThreadPool thread: " +
                $"{Thread.CurrentThread.ManagedThreadId} TheadId is: {state}");
            Thread.Sleep(500);
        }
    }
}
