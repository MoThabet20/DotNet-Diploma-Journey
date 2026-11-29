using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleFileExplorer
{
    public class FileM : BaseClass
    {
        //append method
        public void Append()
        {
            try
            {
                //ask suer to enter directory path
                var dirPath = AskForDirectoryPath("Enter the directory path: ");
                if (dirPath == null) return;
                //ask user to enter file name
                Console.WriteLine("Enter the file name: ");
                var fileName = Console.ReadLine();
                //to combine fileName with directory
                var finalPath = Path.Combine(dirPath, fileName);
                if (!File.Exists(finalPath))
                {
                    Console.WriteLine("this file is already created.");
                    return;
                }
                else
                {
                    //to create file only
                    // using (File.Create(finalPath)) { }
                    Console.WriteLine("Please enter file content");
                    var fileContent = Console.ReadLine();
                    File.AppendAllText(finalPath, "\n" + fileContent);
                    Console.WriteLine("File Appended....");
                }
            }
            catch (UnauthorizedAccessException unex)
            { }
            catch (IOException ioex)
            { }
            catch (ArgumentException ex)
            { }
            catch (Exception ex)
            { }
        }

        //abstract create
        public override void Create()
        { 
            try
            {
                //ask suer to enter directory path
                var dirPath = AskForDirectoryPath("Enter the directory path: ");
                if (dirPath == null)return;
                //ask user to enter file name
                Console.WriteLine("Enter the file name: ");
                var fileName =Console.ReadLine();
                //to combine fileName with directory
                var finalPath= Path.Combine(dirPath, fileName);
                if(File.Exists(finalPath))
                {
                    Console.WriteLine("this file is already created.");
                    return;
                }
                else
                {
                    //to create file only
                    // using (File.Create(finalPath)) { }
                    Console.WriteLine("Please enter file content");
                    var fileContent= Console.ReadLine();
                    File.WriteAllText(finalPath, fileContent);
                    //File.ReadAllText()
                    Console.WriteLine("File Created....");
                }
            }
            catch (UnauthorizedAccessException unex)
            { }
            catch (IOException ioex)
            { }
            catch (ArgumentException ex)
            { }
            catch (Exception ex)
            { }
        }

        //abstract delete
        public override void Delete()
        {
            try
            {
                //ask suer to enter directory path
                var dirPath = AskForDirectoryPath("Enter the directory path: ");
                if (dirPath == null) return;
                //ask user to enter file name
                Console.WriteLine("Enter the file name: ");
                var fileName = Console.ReadLine();
                //to combine fileName with directory
                var finalPath = Path.Combine(dirPath, fileName);
                if (!File.Exists(finalPath))
                {
                    Console.WriteLine("Not Found.");
                    return;
                }
                else
                {
                    File.Delete(finalPath);
                    Console.WriteLine("File deleted....");
                }
            }
            catch (UnauthorizedAccessException unex)
            { }
            catch (IOException ioex)
            { }
            catch (ArgumentException ex)
            { }
            catch (Exception ex)
            { }
        }


    }
}
