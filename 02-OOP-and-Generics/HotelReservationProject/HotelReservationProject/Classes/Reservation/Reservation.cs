using HotelReservationProject.Rooms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelReservationProject.Classes.Reservation
{
    public abstract class Reservation
    {
        #region Properties
        public Customer customer { get; set; }
        public decimal Price { get; set; }
        public virtual IRoom Room { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }


        #endregion

        #region Methods
        public void Add()
        {
            
        }

        public virtual void Create()
        {
            
        }

        public void Delete()
        {
            
        }

        public void Edit()
        {
            
        }

        public abstract void Cancel();

        #endregion

        #region Constructor Options
        #endregion
    }
}

