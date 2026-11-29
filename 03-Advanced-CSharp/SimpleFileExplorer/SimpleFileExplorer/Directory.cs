using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleFileExplorer
{
    public class DirectoryM : BaseClass
    {

        //abstract create
        public override void Create()
        {
            try
            {
                //ask suer to enter directory path
                var dirPath = AskForDirectoryPath("Enter the directory path: ");
                if (dirPath == null) return;
                //ask user to enter directory name
                Console.WriteLine("Enter the directory name: ");
                var directoryName = Console.ReadLine();

                if (Directory.Exists(directoryName))
                {
                    Console.WriteLine("this file is already created.");
                    return;
                }
                else
                {
                    Directory.CreateDirectory(directoryName);
                    Console.WriteLine("Directory Created....");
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
                Console.WriteLine("Enter the directory name: ");
                var directoryName = Console.ReadLine();

                if (!Directory.Exists(directoryName))
                    return;
                else
                {
                    Directory.Delete(directoryName);
                    Console.WriteLine("Directory Deleted....");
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

