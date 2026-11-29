using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventInvoiceExample
{
    public class Inventory
    {
        public void Withdrow(object sender, int id)
        {

        }
        public void CreateInventory(object sender, EventArgs args)
        {
            Console.WriteLine("Inventory Created...");
        }
    }
}
