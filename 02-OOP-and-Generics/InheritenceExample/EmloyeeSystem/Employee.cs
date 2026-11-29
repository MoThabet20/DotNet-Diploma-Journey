using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeesSystem
{
    internal abstract class Employee
    {
        #region Properties
        public string Name { get; set; }
        public string Address { get; set; }
        int _Age;
        public int Age 
        {
            set 
            {
                if(value>=24)
                    _Age = value;
            }
            get { return _Age; }
        }
        public decimal Salary { get; set; }

        string _PhoneNumber;
        public string PhoneNumber 
        {
            set
            {
                if (value.Length==11&& value.All(char.IsDigit))
                    _PhoneNumber = value;
                else
                    Console.WriteLine("Invalid Egyption phone number ");
            }
            get { return _PhoneNumber; }
        }
         public DateTime BirthDate { get; set; }
        List<Allowances> _allowances;
        List<Detections> _detections;
        List<Vacations> _vacations;
        #endregion

        #region Constructor Optoins
        //Default Ctor
        public Employee()
        {
            Name = "";
            Address = "Egypt";
            _Age = 24;
            _PhoneNumber = "";
            _allowances = new List<Allowances>();
            _detections = new List<Detections>();
            _vacations = new List<Vacations>();
        }

        //Copy Ctor
        public Employee(Employee employee)
        {
            Name=employee.Name;
            Address=employee.Address;
            _Age = employee.Age;
            _PhoneNumber= employee.PhoneNumber; 
        }

        //parameterized ctor
        public Employee(string name, int age , decimal salary)
        {
            this.Name = name;
            this.Age = age;
            this.Salary = salary;
        }
        #endregion

        #region Methods
        //print personalData
        public void PrintPersonalData()
        {
            Console.WriteLine($"Name: {Name} \n " +
                $"Address: {Address}  \n" +
                $"BirthDate: {BirthDate}  \n" +
                $"Age: {_Age} \n" +
                $"Phone Number: {_PhoneNumber} \n" +
                $"Salary: {Salary}  \n");
        }
        Allowances allowances1 = new Allowances();
        public decimal CalculateTotalSalary()
        {
            decimal totalAllowances = 0;
            foreach (var allowance in _allowances)
            {
                totalAllowances += allowance.Amount;
            }

            decimal totalDetections = 0;
            foreach (var detection in _detections)
            {
                totalDetections += detection.Amount;
            }
            return (Salary + totalAllowances) - totalDetections;
        }

        public void AddDetection(Detections detections)
        {
            _detections.Add( detections );
        }

        public void AddAllowances(Allowances allowances)
        {
            _allowances.Add( allowances );
        }

        public void AddVacations(Vacations vacations)
        {
            _vacations.Add( vacations );
        }

        public abstract void CalculateSalary();
        #endregion
    }
}
