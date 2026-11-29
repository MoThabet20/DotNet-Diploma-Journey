namespace ParallelProgramming
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var options = new ParallelOptions
            //{
            //    MaxDegreeOfParallelism = Environment.ProcessorCount
            //};
            //Parallel.For(0, 10, options, (i) =>
            //{
            //    Console.WriteLine($"Iteration {i} started on {Thread.CurrentThread.ManagedThreadId}");
            //    Thread.Sleep(1000);
            //    Console.WriteLine($"Iteration {i} finished on {Thread.CurrentThread.ManagedThreadId}");

            //});

            //List<string> names = new List<string> { "Ali","Sara","John","Mike","Lara"};

            //Parallel.ForEach(names, options,(name) =>
            //{
            //    Console.WriteLine($"Iteration {name} started on {Thread.CurrentThread.ManagedThreadId}");
            //    Thread.Sleep(1000);
            //    Console.WriteLine($"Iteration {name} finished on {Thread.CurrentThread.ManagedThreadId}");

            //});

            //for (int i = 0; i < 10; i++)
            //{
            //    Console.WriteLine($"Iteration {i} started on {Thread.CurrentThread.ManagedThreadId}");
            //    Thread.Sleep( 1000 );
            //    Console.WriteLine($"Iteration {i} finished on {Thread.CurrentThread.ManagedThreadId}");

            //}
            //int total = 0;
            //Parallel.For(0, 100, i => total += i);

            Parallel.For(0, 1000, i =>
            {
                File.AppendAllText("log.txt", i.ToString());
            });
        }
    }
}
