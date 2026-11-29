using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritenceExample
{
    internal class Dog :Animal
    {
        public double Speed { get; set; }
        public void Run()
        {
            Weight = "15";

        }

    }
}
