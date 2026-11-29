using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeExample
{
    internal class Circle :IShape
    {
        #region properties
        public double Redius { get; set; }

        public string Name { get; set; }

        public const double bi = 3.14;
        #endregion
        #region Methods
        public  void Area()
        {
            Console.WriteLine($"The Area: {bi*(Redius * Redius)}");
        }

        public  void Permeiter()
        {
            Console.WriteLine($"The permeiter: {2 * (Redius *bi)}");
        }
        #endregion

        #region Constructor options
        public Circle(double reduis)
        {
            Redius = reduis;
        }
        #endregion
    }
}
