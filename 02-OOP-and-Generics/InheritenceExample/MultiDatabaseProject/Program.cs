using BL;

namespace MultiDatabaseProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            IReposotory repo = new BL.SqlServer.Customer();
            repo.Add();
            repo = new BL.MySql.Customer();
            repo.Add();

        }
    }
}
