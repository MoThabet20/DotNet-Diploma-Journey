using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeExample
{
    internal class Squar : IShape
    {
        #region Properties
        public double SideLength { get; set; }

        public string Name { get; set; }
        #endregion

        #region Methods
        public  void Area()
        {
            Console.WriteLine($"The Area: {SideLength*SideLength}");
        }

        public  void Permeiter()
        {
            Console.WriteLine($"The permeiter: {4 * SideLength}");
        }
        #endregion

        #region Constructor options
        public Squar(double sideLength)
        {
            SideLength = sideLength;
        }
        #endregion
    }
}
