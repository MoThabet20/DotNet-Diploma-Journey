using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaLibraryManagement
{
    internal class DVD : MediaItem
    {
        #region Properties
        public string Director { get; set; }
        public TimeSpan RunningTime { get; set; }
        #endregion

        #region Constructor Options
        public DVD()
        {
            
        }
        public DVD(string tittle, Author author, int publisYear, string dirctor,
            TimeSpan runningTime)
            : base(tittle, author, publisYear)
        {
            Director = dirctor;
            RunningTime = runningTime;
        }
        #endregion

        #region Methods
        public override void CheckOut(int MediaItemId)
        {
            //base.CheckOut(MediaItemId);
            Console.WriteLine("Override DVD Function....");
        }
        #endregion
    }
}
