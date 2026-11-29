using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventInvoiceExample
{
    public class Cashier
    {
        public void ReleaseInvoice(object sender, int id)
        {

        }

        public void InvoiceCreated(object sender,EventArgs g)
        {
            Console.WriteLine("Invoice Created Successfully... ");
        }
    }
}
