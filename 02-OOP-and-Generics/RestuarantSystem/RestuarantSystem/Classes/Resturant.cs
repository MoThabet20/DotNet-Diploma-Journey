using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestuarantSystem.Classes
{
    internal class Resturant : User, IReposotry<Resturant>
    {
        #region Properties
        public string Logo { get; set; }
        public string TaxCard { get; set; }
        public string Telephone { get; set; }
        #endregion

        #region Methods
        public void ApproveOrder()
        {

        }

        public void DelivreOrder()
        {

        }

        public override void ShowOrders()
        {

        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Display info from Restuarant");
        }

        public Resturant Add(Resturant entity)
        {
            throw new NotImplementedException();
        }

        public Resturant Update(Resturant entity)
        {
            throw new NotImplementedException();
        }

        public Resturant Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Resturant> GetAll()
        {
            throw new NotImplementedException();
        }

        public Resturant GetById(int id)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Constructor Options
        #endregion

    }
}
