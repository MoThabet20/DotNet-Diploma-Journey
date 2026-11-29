using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicNotificationOOP
{
   // public delegate void Notifiy(string title, string message);
    public class Order
    {
        Action<string, string> myNotifiy;
        //public Notifiy myNotifiy { get; set; }
        public Order(Action<string, string> notifiy)
        {
            myNotifiy = notifiy;
        }

        public void Create()
        {
            myNotifiy("Hello", "Success");
        }
    }
}
