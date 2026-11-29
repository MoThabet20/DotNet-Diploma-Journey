using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleFileExplorer
{
    public abstract class BaseClass
    {
        //list dirctories and files --->shared
        public  void ListDirAndFile()
        {
            try
            {
                string path = AskForDirectoryPath("Enter the folder path or leave empty");
                if (path == null)
                    return;
                if (!Directory.Exists(path))
                {
                    Console.WriteLine("Directory not found");
                    return;
                }
                //list of folders
                Console.WriteLine("------------------------------------");
                Console.WriteLine("\nFolders:");
                var folders = Directory.GetDirectories(path);
                DirectoryInfo directoryInfo = new DirectoryInfo(path);
                var folders2 = directoryInfo.EnumerateDirectories();
                foreach (var folder in folders2)
                {
                    Console.WriteLine($".....{folder.Name}  {folder.CreationTime}.....");
                }
                if (!Directory.Exists(path))
                {
                    Console.WriteLine("folder not found");
                    return;
                }
                //list of files
                Console.WriteLine("------------------------------------");
                Console.WriteLine("\nFiles:");
                var files = Directory.GetFiles(path);
                foreach (var file in files)
                {
                    Console.WriteLine($".....{Path.GetFileName(file)}.....");

                }
                Console.WriteLine("------------------------------------");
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

        public string? AskForDirectoryPath(string prompt)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            string path;
            //validate path
            path = string.IsNullOrWhiteSpace(input)?
                Directory.GetCurrentDirectory(): Path.GetFullPath(input);

            if (!Directory.Exists(path))
            {
                Console.WriteLine("not found");
            }
            return path;

        }

        //abstract create
        public abstract void Create();
        //abstract delete
        public abstract void Delete();

    }
}
