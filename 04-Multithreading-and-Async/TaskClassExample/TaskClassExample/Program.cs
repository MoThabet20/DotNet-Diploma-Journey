
namespace TaskClassExample
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            await Task.Run(() => DoWork(1));
            
           List<int> result= await ReadFromDatabase();
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Everything okey..");

            await Task.Factory.StartNew(()=>
            {
                Console.WriteLine("Loong");
            }, TaskCreationOptions.LongRunning);

            var result1 = ReadFromDatabase();
            var result2 = ReadFromDatabase();
            var result3 = ReadFromDatabase();

            try
            {
                var finalReslt = await Task.WhenAll(result1, result2, result3);

                var firstResult = await Task.WhenAny(result1, result2, result3);
            }

            catch (AggregateException ex)
            {

            }
        }

        private static void DoWork(int taskId)
        {
            Console.WriteLine($"Task {taskId} is starting");

            Thread.Sleep(2000);
            
            Console.WriteLine($"Task {taskId} is completed...");
        }
        
        //Task is return value because task has the status (ex:running , completed..)
        static async Task<List<int>> ReadFromDatabase()
        {
            Console.WriteLine("Reading from the database....");

             await Task.Delay(1000);

            Console.WriteLine("Reading from database is completed...");
            return new List<int> { 1,2,3};
        }
    }
}
