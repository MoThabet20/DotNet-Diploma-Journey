#region General Methods
void PrintMessage(string message)
{

    Console.WriteLine("--------------------------------");
    Console.WriteLine(message);
    Console.WriteLine("--------------------------------");
}

void WelcomeMessage(string message)
{
    Console.Clear();
    Console.WriteLine("************************");
    Console.WriteLine($"welcome in {message}");
    Console.WriteLine("*************************");
}

bool EnterValidNumber(string filedName, out double dNum)
{
    PrintMessage($"Please, Enter {filedName}");

    bool isValid = double.TryParse(Console.ReadLine(), out dNum);
    if (!isValid)
    {
        PrintMessage("Please enter a valid number");
        return false;
    }
    return true;
}
bool EnterValidIntNumber(string filedName, out int Num)
{
    PrintMessage($"Please, Enter {filedName}");

    bool isValid = int.TryParse(Console.ReadLine(), out Num);
    if (!isValid)
    {
        PrintMessage("Please enter a valid number");
        return false;
    }
    return true;
}

string ReadString(string filedName)
{
    Console.WriteLine($"Please Enter {filedName}");
    return Console.ReadLine();
}
bool ReadQuestion(string filedName, out string sAnswer)
{
    sAnswer = string.Empty;
    PrintMessage($" {filedName} press yes or no");
    string sChoice = Console.ReadLine();
    if (!sChoice.Equals("yes", StringComparison.OrdinalIgnoreCase)
        && !sChoice.Equals("no", StringComparison.OrdinalIgnoreCase))
    {
        PrintMessage("Enter a valid Answer..");
        return false;
    }

    sAnswer = sChoice;
    return true;
}
# endregion

#region Apps Methods

#region Basics
// this program to print userName direct
void PrintUserName()
{
    WelcomeMessage(" print name app");
    PrintMessage("MOhamed Thabet");
}
// this program to print userName by taking input from user
void PrintUserNameInput()
{
    WelcomeMessage("print userName.....");
    PrintMessage("Enter your Name: ");
    string sName = Console.ReadLine();
    PrintMessage(sName);
}

double dNum1 = 0, dNum2 = 0, dNum3 = 0;
void SumTwoNumbers()
{

    WelcomeMessage("Sum Two Numbers");

    if (!EnterValidNumber("the First Number", out dNum1))
        return;

    if (!EnterValidNumber("the Second Number", out dNum2))
        return;

    PrintMessage($"The Sum: {dNum1 + dNum2}");
}
void AvgNumbers()
{
    WelcomeMessage("Calculate the average of three numbers");

    if (!EnterValidNumber("the First Number", out dNum1))
        return;

    if (!EnterValidNumber("the Second Number", out dNum2))
        return;

    if (!EnterValidNumber("the third Number", out dNum3))
        return;

    PrintMessage($"The average: {(dNum1 + dNum2 + dNum3) / 3}");
}

void AreaOfRectangle()
{
    WelcomeMessage("Area of rectangle app");
    double hight = 0, width = 0;

    if (!EnterValidNumber("Enter the hight: ", out hight))
        return;

    if (!EnterValidNumber("Enter the width: ", out width))
        return;
    Console.WriteLine($"The area of rectangle: {hight * width}");
}

void AreaOfTriangle()
{
    WelcomeMessage("Area of triangle app");
    double Base = 0, hight = 0;

    if (!EnterValidNumber("Enter the base: ", out Base))
        return;

    if (!EnterValidNumber("Enter the hight: ", out hight))
        return;
    Console.WriteLine($"The area of triangle: {(Base / 2) * hight}");
}

void AreaOfCircule()
{
    WelcomeMessage("Area of Circle app");
    double Diameter = 0;

    if (!EnterValidNumber("Enter the base: ", out Diameter))
        return;

    Console.WriteLine($"The area of Circle: {(3.14 / 4) * Diameter * Diameter}");
}

void HalfNumber()
{

    WelcomeMessage("Half Number App");

    if (!EnterValidNumber("the Number", out dNum1))
        return;

    PrintMessage($"The Half: {dNum1 / 2}");
}

void PrintFullName()
{
    WelcomeMessage("Print Full Name app");
    Console.WriteLine($"Full Name: {ReadString("first name")} {ReadString("second name")}");

}

void SwapTwoNumbers()
{

    WelcomeMessage("Swap Two Numbers App");

    if (!EnterValidNumber("the First Number", out dNum1))
        return;
    double temp = dNum1;
    if (!EnterValidNumber("the Second Number", out dNum2))
        return;
    dNum1 = dNum2;
    dNum2 = temp;
    PrintMessage($"Fist Number: {dNum1}, Second Number: {dNum2}");
}
#endregion

#region Conditions 
void PassOrFail()
{
    WelcomeMessage("Pass Or Fail App");
    double dGrade = 0;
    if (!EnterValidNumber("Enter your grade", out dGrade))
        return;
    //if (dGrade >= 50) Console.WriteLine("Pass");
    //else Console.WriteLine("Fail,try again");

    //short if
    string sResult = (dGrade >= 50) ? "Pass" : "Fail, Hard Luck";
    PrintMessage($"the Result: {sResult}");
}

void CanEnterColledge()
{
    WelcomeMessage("Unversity System App");
    double dGrade = 0;
    string sChoice = null;

    if (!EnterValidNumber("Enter your grade", out dGrade))
        return;
    if (dGrade >= 90)
    {
        PrintMessage("Congratulation ,Welcome in general department");
        return;
    }
    sChoice = ReadString("Can you pay in our private department (press yes or no)?");

    if (!sChoice.Equals("yes", StringComparison.OrdinalIgnoreCase)
        && !sChoice.Equals("no", StringComparison.OrdinalIgnoreCase))
    {
        PrintMessage("Enter a valid choice");
        return;
    }
    bool bCanPay = sChoice.Equals("yes", StringComparison.OrdinalIgnoreCase);

    PrintMessage((bCanPay) ? "Welcome in the private department" : "Good luck");

}

void OddOrEven()
{
    WelcomeMessage("Odd Or Even App");
    double dNum = 0;
    if (!EnterValidNumber("Enter the Number: ", out dNum))
    {
        PrintMessage("Enter a valid Number");
        return;
    }
    PrintMessage((dNum % 2 == 0) ? "Even Number" : "Odd Number");
}

void CentureOfYear()
{
    WelcomeMessage("Centure Of Year App");
    double dyear = 0;
    if (!EnterValidNumber("Enter the Number: ", out dyear))
    {
        PrintMessage("Enter a valid Number");
        return;
    }
    if (dyear % 100 == 0)
        PrintMessage((dyear / 100).ToString());
    else
        PrintMessage(((dyear / 100) + 1).ToString());
}

void ValidatePrecentage()
{
    WelcomeMessage("Validate Precentage App");
    double dPrecentage = 0;
    if (!EnterValidNumber("Enter the Precentage: ", out dPrecentage))
    {
        PrintMessage("Enter a valid Number");
        return;
    }
    PrintMessage((dPrecentage <= 100 || dPrecentage > 0) ? "Valid dPrecentage" : "Not Valid dPrecentage");
}

void WhichIsGreater()
{
    WelcomeMessage("Which Is Greater App");
    double dFirstNum = 0, dSecondNum = 0;
    if (!EnterValidNumber("Enter the First Number: ", out dFirstNum))
    {
        PrintMessage("Enter a valid Number");
        return;
    }

    if (!EnterValidNumber("Enter the Second Number: ", out dSecondNum))
    {
        PrintMessage("Enter a valid Number");
        return;
    }
    if (dFirstNum == dSecondNum)
    {
        PrintMessage("Both numbers is equals");
        return;
    }
    PrintMessage((dFirstNum > dSecondNum) ? "First Number is grater"
        : "Second Number is grater");
}

void Compare3Numbers()
{
    WelcomeMessage("Which Is Greater App");
    double dFirstNum = 0, dSecondNum = 0, dThirdNum = 0;
    if (!EnterValidNumber("Enter the First Number: ", out dFirstNum))
    {
        PrintMessage("Enter a valid Number");
        return;
    }

    if (!EnterValidNumber("Enter the Second Number: ", out dSecondNum))
    {
        PrintMessage("Enter a valid Number");
        return;
    }

    if (!EnterValidNumber("Enter the Third Number: ", out dThirdNum))
    {
        PrintMessage("Enter a valid Number");
        return;
    }

    if (dFirstNum > dSecondNum && dFirstNum > dThirdNum)
        PrintMessage($"{dFirstNum} is the greatest");
    else if (dSecondNum > dFirstNum && dSecondNum > dThirdNum)
        PrintMessage($"{dSecondNum} is the greatest");
    else
        PrintMessage($"{dThirdNum} is the greatest");
}

void SalesSalary()
{
    WelcomeMessage("Welcome in our Company..");
    double dFixedSalary = 0, dTotalSales = 0, dComition = 0;

    if (!EnterValidNumber("Please Enter your fixed salary", out dFixedSalary))
    {
        PrintMessage("Enter a valid Number");
        return;
    }

    if (!EnterValidNumber("Please Enter your total sales", out dTotalSales))
    {
        PrintMessage("Enter a valid Number");
        return;
    }
    if (dTotalSales >= 500000)
        dComition = 0.01;
    else if (dTotalSales >= 100000)
        dComition = 0.02;
    else if (dTotalSales >= 50000)
        dComition = 0.03;
    PrintMessage($"Hard work broo, your comition is: {dTotalSales * dComition}\n" +
        $"Total Salary is: {dFixedSalary + (dTotalSales * dComition)}");
}

void MainProgram()
{
    bool bIsWorking = true;
    while (bIsWorking)
    {
        WelcomeMessage("Problem Solving app");
        PrintMessage($"1-print Name\n" +
            $"2- print userName\n" +
            $"3-Sum two numbers\n" +
            $"4-Avg three numbers\n" +
            $"5-AreaOfRectangle\n" +
            $"6-AreaOfTriangle\n" +
            $"7-AreaOfCircule\n" +
            $"8-Print Full Name\n" +
            $"9-HalfNumber\n" +
            $"10-SwapTwoNumbers\n" +
            $"11-PassOrFail\n" +
            $"12-CanEnterColledge\n" +
            $"13-Odd Or Even\n" +
            $"14-Centure of year\n" +
            $"15-Validate Precentage\n" +
            $"16-Which is greater\n" +
            $"17-Compare 3 numbers\n" +
            $"18-Sales Salary\n" +
            $"19-SumFromOneTo99\n" +
            $"20-MultiplyFromOneToN\n" +
            $"21-SumFromNINputToOne\n" +
            $"22-SubstractToN\n" +
            $"23-MaxOfUserInput");
        double nUserChoice = 0;
        EnterValidNumber("Enter your choice", out nUserChoice);
        SelectProgram(nUserChoice);

        string sChoice = string.Empty;
        bool isValid = ReadQuestion("Are you want to continue", out sChoice);
        bIsWorking = (sChoice == "yes");
    }
}

void SelectProgram(double choice)
{
    switch (choice)
    {
        case 1:
            PrintUserName();
            break;
        case 2:
            PrintUserNameInput();
            break;
        case 3:
            SumTwoNumbers();
            break;
        case 4:
            AvgNumbers();
            break;
        case 5:
            AreaOfRectangle();
            break;
        case 6:
            AreaOfTriangle();
            break;
        case 7:
            AreaOfCircule();
            break;
        case 8:
            PrintFullName();
            break;
        case 9:
            HalfNumber();
            break;
        case 10:
            SwapTwoNumbers();
            break;
        case 11:
            PassOrFail();
            break;
        case 12:
            CanEnterColledge();
            break;
        case 13:
            OddOrEven();
            break;
        case 14:
            CentureOfYear();
            break;
        case 15:
            ValidatePrecentage();
            break;
        case 16:
            WhichIsGreater();
            break;
        case 17:
            Compare3Numbers();
            break;
        case 18:
            SalesSalary();
            break;
        case 19:
            SumFromOneTo99();
            break;
        case 20:
            MultiplyFromOneToN();
            break;
        case 21:
            SumFromNINputToOne();
            break;
        case 22:
            SubstractToN();
            break;
        case 23:
            MaxOfUserInput();
            break;

    }
}


#endregion

void SumFromOneTo99()
{
    WelcomeMessage("Sum From One To 99 App");
    int nSum = 0;
    for (int i = 0; i <= 99; i++)
    {
        nSum += i;
    }
    PrintMessage($"The Sum: {nSum}");
}

void MultiplyFromOneToN()
{
    WelcomeMessage("Multiply From One To N");
    int nLimit = 0;
    int nTotal = 0;
    if (!EnterValidIntNumber("Enter the Limited Number", out nLimit))
    {
        PrintMessage("Error, enter a valid number");
        return;
    }
    for (int i = 1; i <= nLimit; i++)
    {
        nTotal *= i;
    }
    PrintMessage($"The Result: {nTotal}");
}

void SumFromNINputToOne()
{
    WelcomeMessage("Sum From N INput To One App");
    int nNumber = 0, nSum = 0, nUserInput = 0;

    if (!EnterValidIntNumber("Enter Max Number: ", out nNumber))
    {
        PrintMessage("Enter a valid number");
        return;
    }

    for (int i = nNumber; i >= 1; i--)
    {
        if (!EnterValidIntNumber("Enter a Number: ", out nUserInput))
        {
            PrintMessage("Enter a valid number");
            return;
        }
        nSum += nUserInput;
    }
    PrintMessage($"The Sum Result: {nSum}");
}

void SubstractToN()
{
    WelcomeMessage("Substract To N INput App");
    int nNumber = 0, nSubstract = 0, nUserInput = 0;

    if (!EnterValidIntNumber("Enter Max Number: ", out nNumber))
    {
        PrintMessage("Enter a valid number");
        return;
    }

    for (int i = 1; i <= nNumber; i++)
    {
        if (!EnterValidIntNumber("Enter a Number: ", out nUserInput))
        {
            PrintMessage("Enter a valid number");
            return;
        }
        nSubstract -= nUserInput;
    }
    PrintMessage($"The Substract Result: {nSubstract}");
}

void MaxOfUserInput()
{
    WelcomeMessage("Max Of User Input App");
    int nNumber = 0, nMax = 0, nUserInput = 0;

    if (!EnterValidIntNumber("Enter Max Number: ", out nNumber))
    {
        PrintMessage("Enter a valid number");
        return;
    }

    for (int i = 1; i <= nNumber; i++)
    {
        if (!EnterValidIntNumber("Enter a Number: ", out nUserInput))
        {
            PrintMessage("Enter a valid number");
            return;
        }
        if (nUserInput > nMax)
            nMax = nUserInput;
    }
    PrintMessage($"The Max Number Result: {nMax}");
}

#region Loops 

#endregion

#endregion

#region Main 


MainProgram();

#endregion

