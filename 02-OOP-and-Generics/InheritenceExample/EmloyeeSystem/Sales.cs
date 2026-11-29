using EmployeesSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeesSystem
{
    internal class Sales : Employee
    {
        #region Properties
        public decimal Comion { get; set; }
        #endregion

        #region Constructor Options
        public Sales()
        {

        }
        public Sales(string name, int age, decimal salary) : base(name, age, salary)
        {

        }
        public Sales(Sales sales)
        {

        }

        public override void CalculateSalary()
        {
            //Custom logic
        }
        #endregion
    }
}
