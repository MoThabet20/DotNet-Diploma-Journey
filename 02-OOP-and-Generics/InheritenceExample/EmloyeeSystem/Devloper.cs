using EmployeesSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeesSystem
{
    internal class Devloper : Employee
    {
        #region Properties
        public decimal ratePerYear { get; set; }
        #endregion

        #region methods
        public void OverTime()
        {

        }

        public override void CalculateSalary()
        {
            //Custom logic
        }
        #endregion

        # region Costructor Options
        public Devloper() 
        {
            Console.WriteLine("Welcome world");
        }
        public Devloper(string name, int age, decimal salary) : base(name, age, salary) 
      
        {
            
        }
        public Devloper(Devloper dv)
        {
            
        }
        #endregion
    }
}
