using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestuarantSystem.Classes
{
    public class Client : User, IReposotry<Client>
    {
        #region properties
        public int Flat { get; set; }
        public int Floor { get; set; }
        public string SecondPhone { get; set; }
        public string DeliverLocation { get; set; }
        #endregion

        #region Methods
        public void SendOrder()
        {

        }

        public void ReceiveOrder() 
        {

        }

        public override void ShowOrders() 
        {

        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Display info from client");   
        }

        public Client Add(Client entity)
        {
            throw new NotImplementedException();
        }

        public Client Update(Client entity)
        {
            throw new NotImplementedException();
        }

        public Client Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Client> GetAll()
        {
            throw new NotImplementedException();
        }

        public Client GetById(int id)
        {
            throw new NotImplementedException();
        }


        #endregion

        #region Constructor Options
        public Client()
        {

        }
        public Client(int flatNu,int floorNu,string phone2,string delivLoc,
            int id , string name, string phoneUser, string city)
            :base(id,name,phoneUser,city)
        {
            Flat = flatNu;
            Floor = floorNu;
            SecondPhone = phone2;
            DeliverLocation = delivLoc;
        }
        #endregion

    }
}
