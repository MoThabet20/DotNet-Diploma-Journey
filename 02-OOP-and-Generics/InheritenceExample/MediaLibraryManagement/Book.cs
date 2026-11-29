using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaLibraryManagement
{
    internal class Book : MediaItem
    {
        #region properties
        public int NumberOfPages { get; set; }
        #endregion

        #region Constructor Options
        public Book()
        {
            
        }
        public Book(string tittle , Author author, int publisYear,int numOfPages):
            base(tittle,author,publisYear)
        {
            this.NumberOfPages = numOfPages;
        }
        public override void CheckOut(int MediaItemId)
        {
           // base.CheckOut(MediaItemId);
            Console.WriteLine("Override Function....");
        }
        #endregion
    }
}
