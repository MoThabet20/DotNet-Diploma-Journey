namespace SimpleFileExplorer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FileM fileM = new FileM();
            BaseClass directoryM = new DirectoryM();
            //welcome user
            Console.WriteLine("Hello, World!");
            while (true)
            {
                PrintMenu();
                Console.WriteLine("choose from 0 to 6");
                var input = Console.ReadLine();
                    switch (input)
                {
                    case "1":
                        fileM.ListDirAndFile();
                        break;
                    case "2":
                        fileM.Create();
                        break;
                    case "3":
                        fileM.Append();
                        break;
                    case "4":
                        fileM.Delete();
                        break;
                    case "5":
                        directoryM.Create();
                        break;
                    case "6":
                        directoryM.Delete();
                        break;
                    case "0":
                         Exit();
                        return;
                    default:
                        break;


                }
                if(input!="0")
                {
                    Console.WriteLine("\nPress Enter to Continue....");
                    Console.WriteLine();
                    Console.Clear();
                }

            }


        }
        static void PrintMenu()
        {
            Console.WriteLine("================================================");
            Console.WriteLine("        File System Demo (C# Switch-Case)");
            Console.WriteLine("================================================");
            Console.WriteLine("1)-List directories and files\n" +
                "2)-Create file\n" +
                "3)Append to file\n" +
                "4)Delete file\n" +
                "5)-Create directory\n" +
                "6)-Delete directory\n" +
                "0)-Exit");
            Console.WriteLine("================================================");
        }
        
        //Exit ---->shared
        static void Exit()
        {
            Console.WriteLine("Thank you");
            return;
        }
    }
}
