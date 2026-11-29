using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeesSystem
{
    internal class Allowances
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public Employee employee { get; set; }
    }
}
