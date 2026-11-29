namespace GenericDelegates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region ActionDelegates 
            //Action<string> action = LogFile;
            //action += LogSql;
            //action += LogOrcale;
            //action += (message) => Console.WriteLine(message);
            //action += delegate (string message)
            //{ Console.WriteLine(message); };
            //action("Helooooo");
            #endregion

            #region FuncDelegates 
            //Func<int, int, int> Calculator=Add;
            //var result= Calculator(5, 11);
            //var result = Calculator((x, y) => x * y);
            #endregion 
            
            Predicate<string> predicate=(word)=>word.Length>0;
        }

        #region Action Delegates 
        static void LogFile(string message)
        {
            Console.WriteLine(message);
        }
        static void LogSql(string message)
        {
            Console.WriteLine(message);
        }
        static void LogOrcale(string message)
        {
            Console.WriteLine(message);
        }
        #endregion

        #region Func Delegates 
        static int Add(int num1, int num2)
        { return num1 + num2; }
        static int Subtract(int num1, int num2)
        { return num1 - num2; }

        static int Calculator(Func<int, int, int> Cal)
        {
            return Cal(5, 11);
        }
        #endregion 

    }
}
