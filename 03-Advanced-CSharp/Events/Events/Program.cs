namespace Events
{
    internal class Program
    {
        static void Main(string[] args)
        {
           CalculateSalary oCalculateSalary = new CalculateSalary();
            Employee ahmed = new Employee();
            oCalculateSalary.SalaryCompleted += ahmed.ReceiveSalary;
            Employee mohamed = new Employee();
            oCalculateSalary.SalaryCompleted += mohamed.ReceiveSalary;
            Employee mostafa = new Employee();
            oCalculateSalary.SalaryCompleted += mostafa.ReceiveSalary;
            oCalculateSalary.CreateSalarySheet();
        }
    }
}
