using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2
{
    enum Gender
    {
        Male = 0,
        Female = 1,
    }

    internal class person
    {
        public int id {  get; set; }
        public Gender Type;        
    }
}
