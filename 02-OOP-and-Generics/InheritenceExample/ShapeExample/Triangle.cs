using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeExample
{
    internal class Triangle :IShape
    {
        #region Properties
        public double Base { get; set; }
        public double Hight { get; set; }
        public double Side1 { get; set; }
        public string Name { get; set; }
        #endregion

        #region Methods
        public  void Area()
        {
            Console.WriteLine($"The Area: {0.5* Base * Hight}");
        }

        public  void Permeiter()
        {
            Console.WriteLine($"The permeiter: {Base+ Hight+Side1}");
        }
        #endregion

        #region Constructor options
        public Triangle(double basse, double hight, double side1)
        {
            Base = basse;
            Hight = hight;
            Side1 = side1;

        }
        #endregion
    }
}
