using ExtensionMethods.EXMethods;

namespace ExtensionMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region built-in datatype examples
            string word = "i am moohamed thabet \ni am a full stack engieer\nend";
            string[] lines = word.SplitLines();
            foreach (var item in lines)
            {
                Console.WriteLine(item);
            }

            int x = 4;
            Console.WriteLine(x.IsEven());
            #endregion

            #region user-defined datatype example
            Employee emp = new Employee();
            emp.Hire();
            #endregion
        }
    }
}
