namespace CommonFileLifeActions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            SmallText();
            TextLinesLazy();
            LargeTextFile();
            ReadAllBytes();
            BigBytesFGile();
            MemroyMappedFile();
        }

        static void SmallText()
        {
            string text = File.ReadAllText("notes.txt");     // UTF-8 by default
            string[] lines = File.ReadAllLines("notes.txt"); // array of lines
        }

        static void TextLinesLazy()
        {
            foreach (string line in File.ReadLines("notes.txt"))
            {
                Console.WriteLine(line);
            }
        }

        static void LargeTextFile()
        {
            using var fs = new FileStream("notes.txt", FileMode.Open, FileAccess.Read);
            using var reader = new StreamReader(fs, detectEncodingFromByteOrderMarks: true);

            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }

        static void ReadAllBytes()
        {
            byte[] data = File.ReadAllBytes("image.jpg");
        }

        static void BigBytesFGile()
        {
            byte[] buffer = new byte[8192];

            using var fs = new FileStream("video.bin", FileMode.Open, FileAccess.Read, FileShare.Read);
            int read;
            while ((read = fs.Read(buffer, 0, buffer.Length)) > 0)
            {
                // process buffer[0..read)
            }
        }

        static void MemroyMappedFile()
        {
            using var mmf = System.IO.MemoryMappedFiles.MemoryMappedFile.CreateFromFile("huge.bin");
            using var accessor = mmf.CreateViewAccessor(0, 0, System.IO.MemoryMappedFiles.MemoryMappedFileAccess.Read);
            int value = accessor.ReadInt32(0);

        }
    }
}
