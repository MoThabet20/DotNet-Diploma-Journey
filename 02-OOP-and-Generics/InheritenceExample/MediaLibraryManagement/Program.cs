using System.ComponentModel.Design;

namespace MediaLibraryManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome in Library system");
            Author author = new Author();
            author.Name = "Amr Diab";
            MediaItem mediaItem = new MediaItem("Songs", author,2026);
            MediaItem mediaItem2 = new Book("7 habits",author,1987,250);
            MediaItem mediaItem3 = new AudioBook("Wedding party", author, 2005, 25.6);

            List<MediaItem> mediaItems = new List<MediaItem>();
            mediaItems.Add(mediaItem);
            mediaItems.Add(mediaItem2);
            mediaItems.Add(mediaItem3);
            DetectMediaType(mediaItems);
            Console.WriteLine("******************************");
            CheckOut(mediaItems);
        }
        static void DetectMediaType(List<MediaItem>media)
        {
            foreach (var item in media)
            {
                if (item is Book)
                {
                    Console.WriteLine(item.Tittle);
                    Console.WriteLine();
                }


                else if (item is AudioBook)
                {
                    Console.WriteLine(item.Tittle);
                    Console.WriteLine();
                }

                else if (item is MediaItem)
                {
                    Console.WriteLine("Abstract Media");
                    Console.WriteLine(item.Tittle);
                    Console.WriteLine();
                }
            }

        }

        static void CheckOut(List<MediaItem>lstItems)
        {
            foreach (var item in lstItems)
            {
                item.CheckOut(item.MediaItemId);
            }
        }
    }
}
