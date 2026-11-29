using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqFullFeatures
{
    public class OrderRecord
    {
        public int OrderID { get; set; }
        public int ItemID { get; set; }
        public string IttemName { get; set; }
        public string ItemCategoryy { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public string TotalPrice { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string ShippingAddress { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Postalcode { get; set; }
    }
}
