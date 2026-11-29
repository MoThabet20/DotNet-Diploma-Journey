using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeExample
{
    internal class Rectangle : IShape
    {
        #region Properties
        public double Width { get; set; }
        public double Length { get; set; }

        public string Name { get; set; }
        #endregion
        #region Methods
        public  void Area()
        {
            Console.WriteLine($"The Area: {Width * Length}");
        }

        public  void Permeiter()
        {
            Console.WriteLine($"The permeiter: {2 * (Width + Length)}");
        }
        #endregion

        #region Constructor options
        public Rectangle(double width, double length)
        {
            Width = width;
            Length = length;
        }
        #endregion
    }
}
