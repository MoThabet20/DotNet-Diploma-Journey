using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events
{
    public delegate void SalaryFormula(string message);
    
    public class CalculateSalary
    {
        public event SalaryFormula SalaryCompleted;

        public void CreateSalarySheet()
        {
            //
            //
            //
            OnSalaryCompleted();
        }

        void OnSalaryCompleted()
        {
            SalaryCompleted?.Invoke("Hello, new month");
        }
    }
}
