using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicNotificationOOP
{
    public class SMSNotification : INotification
    {
        public void Send(string tittle, string message)
        {
            Console.WriteLine(message);
        }
    }
}
