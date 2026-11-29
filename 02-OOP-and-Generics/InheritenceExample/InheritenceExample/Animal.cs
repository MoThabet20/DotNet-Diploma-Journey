using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritenceExample
{
    internal class Animal : Pet
    {

        public string SkinColor { get; set; }
        public string EyeColor { get; set; }
        

        public void Sleep ()
        {
            Console.WriteLine("Good bye");
        }

        public void Eat()
        {
            Console.WriteLine("Eating");
        }

    }
}
