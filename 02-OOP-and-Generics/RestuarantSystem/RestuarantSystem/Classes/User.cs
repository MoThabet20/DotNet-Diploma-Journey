using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestuarantSystem.Classes
{
    public abstract class User
    {
        #region Properties
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string City { get; set; }
        public string Locatoin { get; set; }
        #endregion

        #region Methods
        public void Login(string userName, string password)
        {
            
        }

        public abstract void ShowOrders();

        public virtual void DisplayInfo()
        {
           
            Console.WriteLine($"Display Info from User ");
        }
        #endregion

        #region Constructor
        public User()
        {
            
        }
        public User(int id, string name, string phoneNumber, string city)
        {
            Id=id; Name=name; PhoneNumber=phoneNumber; City=city; 
        }
        #endregion

    }
}
