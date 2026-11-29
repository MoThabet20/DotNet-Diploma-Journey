using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelReservationProject.Classes
{
    public enum ComponentTypes
    {
        HomeFurnature=1,
        Device, Furniture
    }

    public class Components
    {
        #region Properties
        public int Id { get; set; }
        public string Name { get; set; }
        public ComponentTypes Type {  get; set; }
        #endregion
    }
}
