namespace CalculateEmployeeSalaryExample
{
    internal class Program
    {
        static void PrintMessage(string message)
        {
           PrintMessage("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%");
           PrintMessage(message);
           PrintMessage("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%");
        }

        static int GetNumberOfEmployees()
        {
            PrintMessage("Please enter the employee numbers: ");
            int nEmployeeNumber = Convert.ToInt32(Console.ReadLine());
            return nEmployeeNumber;
        }

        static void InputEmployeeInfo(ref string sEmpName, ref double dNumOfHours, ref decimal dBsalary,int i)
        {
            PrintMessage($"Enter the name for Employee #{i + 1}:");
            sEmpName = Console.ReadLine();
            //2- number of hours
            PrintMessage($"Enter the number of hours for Employee #{i + 1}:");
            dNumOfHours = Convert.ToDouble(Console.ReadLine());
            //3- base salary
            PrintMessage($"Enter the base salary for Employee #{i + 1}:");
            dBsalary = Convert.ToDecimal(Console.ReadLine());
        }
        
        static void Main(string[] args)
        {
            int nEmployeeNumber = 0;
            double dOvertime = 0;
            decimal dTotal = 0;
            double dBouns = 0;
            
            
            PrintMessage("Welcome in our company");

            //read employee numbers
            GetNumberOfEmployees();
                                 
                                   
            //loop on employee to read:
            for (int i = 0; i < nEmployeeNumber; i++)
            {
                string sEmployeeName = string.Empty;
                double dNumberOfHours = 0;
                decimal dBaseSalary = 0;

                InputEmployeeInfo(ref sEmployeeName, ref dNumberOfHours, ref dBaseSalary, i);

                if ( dNumberOfHours > 40 )
                {
                   PrintMessage("Congratulation on this hard work broo..");
                    dOvertime= dNumberOfHours-40;
                   PrintMessage($"you have a bouns this month: {dOvertime} hours");
                    dBouns = ((double)dBaseSalary / dNumberOfHours) * dOvertime;
                    dTotal = dBaseSalary + (decimal)dBouns;
                   PrintMessage($"the total salary: {dTotal}\nthe base salary: {dBaseSalary}\nthe bouns salary: {dBouns}");

                }
               PrintMessage("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%");
            }
            
            
            //if hours number > 40 ==> overtime
            // output: toatl salary after adding bounsof the overtime work
        }
    }
}
