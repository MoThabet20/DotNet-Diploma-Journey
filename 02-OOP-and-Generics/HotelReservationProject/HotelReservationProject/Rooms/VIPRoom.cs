using HotelReservationProject.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelReservationProject.Rooms
{
    internal class VIPRoom : IRoom
    {
        #region Properties
        public int Id { get; set; }
        public List<Components> Components { get; set; }
        public string Facilites { get; set; }
        public decimal Price { get; set; }
        public Building building { get; set; }
        #endregion

        #region Methods
        public void CheckIn()
        {
            throw new NotImplementedException();
        }

        public void CheckOut()
        {
            throw new NotImplementedException();
        }

        public void Clean()
        {
            throw new NotImplementedException();
        }

        public void IsAvailable()
        {
            throw new NotImplementedException();
        }
        #endregion


        #region Constructor Options
        #endregion
    }
}
