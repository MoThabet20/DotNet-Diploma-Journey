using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelReservationProject.Classes.Reservation
{
    internal interface IReposotry<t> where t : class
    {
        public void Create();
        public void Add();
        public t Edit(t entity, t entity2);
        public void Delete();
    }
}
