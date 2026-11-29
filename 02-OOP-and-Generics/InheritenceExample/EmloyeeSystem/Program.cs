namespace EmployeesSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Employee employee1 = new Admin();
            Employee employee2 = new Sales();
            Employee employee3 = new Devloper();

            Employee employee4 = new Devloper();
            Employee employee5 = new Admin();
            Employee employee6 = new Sales();
            List<Employee> list = new List<Employee>();
            list.Add(employee1);
            list.Add(employee2);
            list.Add(employee3);
            list.Add(employee4);
            list.Add(employee5);
            list.Add(employee6);

            CalculateSalary(list);

        }
        static void CalculateSalary(List<Employee>list)
        {
            foreach (var item in list)
            {
                if (item is Devloper)
                {
                    Console.WriteLine("Salary is very good");
                    Console.WriteLine();
                }
                else if (item is Admin)
                {
                    Console.WriteLine("Your the one man show");
                    Console.WriteLine("Salary is the best");
                    Console.WriteLine();
                }
                else if (item is Sales)
                {
                    Console.WriteLine("Hello Marketing man");
                    Console.WriteLine("Salary not limited");
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("Hello Abastract man");
                    Console.WriteLine("Salary is good");
                    Console.WriteLine();
                }
            }
        }
    }
}
