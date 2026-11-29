using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestuarantSystem.Classes
{
    internal class Admin :User, IReposotry<Admin>
    {
        #region Properties
        public string JobName{ get; set; }
        #endregion

        #region Methods
        public override void ShowOrders()
        {

        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Display info from admin");
        }
        public void CancelOrder() 
        {
            
        }
        public void ContactUser() 
        {

        }

        public Admin Add(Admin entity)
        {
            throw new NotImplementedException();
        }

        public Admin Update(Admin entity)
        {
            throw new NotImplementedException();
        }

        public Admin Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Admin> GetAll()
        {
            throw new NotImplementedException();
        }

        public Admin GetById(int id)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Constructor Options
        #endregion
    }
}
