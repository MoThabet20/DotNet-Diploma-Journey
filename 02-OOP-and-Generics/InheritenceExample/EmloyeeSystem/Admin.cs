using EmployeesSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeesSystem
{
    internal class Admin:Employee
    {
        #region Properties
        public decimal DefaultAllownces { get; set; }
        #endregion

        #region Methods
        public void CreateMeetings()
        {

        }
        public void HiringEmplyees()
        {

        }

        public override void CalculateSalary()
        {
            //Custom logic
        }
        #endregion

        #region Constructor Options
        public Admin()
        {
            
        }
        public Admin(string name,int age, decimal salary):base(name,age,salary)
        {
            
        }
        public Admin(Admin admin)
        {
            
        }
        #endregion
    }
}
