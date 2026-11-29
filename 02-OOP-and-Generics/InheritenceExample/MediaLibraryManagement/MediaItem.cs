using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace MediaLibraryManagement
{
    internal class MediaItem
    {
        #region Properties
        public int MediaItemId { get; set; }
        public string Tittle { get; set; }
        public int PublishYear { get; set; }
        public Author author { get; set; }
        public bool IsAvailable { get; set; }
        #endregion

        #region Methods
        public static void Create() { }
        public static void Edit() { }
        public static void Delete() { }

        //Overloading ---> Polymorphism types
        public  virtual void  CheckOut(int MediaItemId)
        {
            int s = 5;
            Console.WriteLine("Base Class");
        }

        public static void CheckOut(double MediaItemId)
        {

        }
        public static void CheckOut(MediaItem mediaItem)
        {

        }
        #endregion

        #region Constructor
        public MediaItem()
        {
            
        }
        public MediaItem(string tittle, Author auth, int pubYear =0)
        {
            this.Tittle = tittle;
            this.author = auth;
            this.PublishYear = pubYear;
            this.IsAvailable = true;
        }
        #endregion
    }
}
