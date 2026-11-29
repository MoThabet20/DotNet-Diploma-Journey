using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaLibraryManagement
{
    internal class AudioBook:MediaItem
    {
        #region properties
        public double TrackLength { get; set; }
        #endregion

        #region Constructor Options
        public AudioBook()
        {
            
        }
        public AudioBook(string tittle, Author author, int publisYear,double trackLength)
            :base(tittle, author, publisYear)
        {
            this.TrackLength = trackLength;
        }
        #endregion

        #region Methods
        public override void CheckOut(int MediaItemId)
        {
            //base.CheckOut(MediaItemId);
            Console.WriteLine("Override AudioBook Function....");
        }
        #endregion
    }
}
