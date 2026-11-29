using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

                            //***No inheritence in struct*** 
namespace Day2
{
    internal struct Complex
    {
        public int Real;
        public int Img;
        //my own constructor
        public Complex(int real, int img) 
        {
            Real = real;
            Img = img;
        }
        //operator overloading
        public static Complex operator +(Complex a,Complex b)
        {
            Complex c;
             c.Real = a.Real+ b.Real;
            c.Img = a.Img+ b.Img;
            return c;
        }
        //convert from integer to complex
        public static implicit operator Complex(int num)
        {
            Complex c = new Complex(num, 0);
            return c;
        }
    }
}
