using System.Text;

namespace WayToDealWithFile
{
    public static class FileHelper
    {
        //support UTF-8
        public static Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        //ask for directory path
        private static string Normalize(string path)
            => Path.GetFullPath(path ?? throw new ArgumentException());

        private static void EnsureDirectory(string fullFilepath)
        {
            var dir = Path.GetDirectoryName(fullFilepath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }

        //create
        public static void Create(string path, string content)
        {
            //ask suer to enter directory path
            var full = Normalize(path);
            //ensure if directory exists
            EnsureDirectory(full);
            //ask user to enter file name
            Console.WriteLine("Enter the file name: ");
            var fileName = Console.ReadLine();
            //to combine fileName with directory
            //var finalPath = Path.Combine(full, fileName);
            if (File.Exists(full))
            {
                Console.WriteLine("this file is already created.");
                return;
            }
            else
            {
                File.WriteAllText(full, content ?? string.Empty, Utf8NoBom);
                Console.WriteLine("File Created with content....");
            }
        }

        //Read
        public static string ReadAll(string path)
        {
            //ask suer to enter directory path
            var full = Normalize(path);
            if (!File.Exists(full))
            {
                EnsureDirectory(full);
                File.WriteAllText(full, string.Empty, Utf8NoBom);
                return string.Empty;
            }
            return File.ReadAllText(full, Utf8NoBom);


        }

        public static void Append(string path, string content)
        {
            //ask suer to enter directory path
            var full = Normalize(path);
            EnsureDirectory(full);
            //ask user to enter file name
            Console.WriteLine("Enter the file name: ");
            var fileName = Console.ReadLine();
            //to combine fileName with directory
            //var finalPath = Path.Combine(dirPath, fileName);
            //to create file only
            // using (File.Create(finalPath)) { }
            Console.WriteLine("Please enter file content");
            var fileContent = Console.ReadLine();
            File.AppendAllText(full, "\n" + fileContent, Utf8NoBom);
            Console.WriteLine("File Appended....");

        }

        //TryCreate
        public static bool TryCreate(string path, string content)
        {
            try { Create(path, content); return true; }
            catch { return false; }
        }
        //Tryread
        public static bool TryReadAll(string path, string content)
        {
            try
            {
                content = ReadAll(path); return true;
            }
            catch
            {
                content = null; return false;
            }
        }

        //Append
        //delete
        public static bool Delete(string path)
        {
            //ask suer to enter directory path
            var full = Normalize(path);
            EnsureDirectory(full);
            if (!File.Exists(full)) return false;
            File.Delete(full);
            return true;
        }

    }
}
