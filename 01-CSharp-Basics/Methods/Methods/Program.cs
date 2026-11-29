// See https://aka.ms/new-console-template for more information

double ReadNumber (string message)
{
    Console.WriteLine("****************");
    Console.WriteLine(message);
    Console.WriteLine("****************");
    
    double nNumber = 0;
    bool isValid = double.TryParse(Console.ReadLine(), out nNumber);
    return nNumber;
}

void PrintMessage(string message)
{
    Console.WriteLine("---------------------");
    Console.WriteLine(message);
    Console.WriteLine("---------------------");
}

double Addtion(double nFirstNumber, double nSecondNumber)
{
    return nFirstNumber + nSecondNumber;
}

double Substraction(double nFirstNumber, double nSecondNumber)
{
    return nFirstNumber - nSecondNumber;
}

double Multiply(double nFirstNumber, double nSecondNumber)
{
    return nFirstNumber * nSecondNumber;
}

double Divide(double nFirstNumber, double nSecondNumber)
{
    return nFirstNumber / nSecondNumber;
}

char ReadOperator(string message)
{
    Console.WriteLine("****************");
    Console.WriteLine(message);
    Console.WriteLine("****************");

    char cOperator = '\0';
    bool isValid = char.TryParse(Console.ReadLine(), out cOperator);
    return cOperator;
}

double nFirstNumber = ReadNumber("Enter the first number: ");
if(nFirstNumber == 0)
{
    Console.WriteLine("Please enter a valid number");
    return ;
}

double nSecondNumber = ReadNumber("Enter the second number: ");
if (nSecondNumber == 0)
{
    Console.WriteLine("Please enter a valid number");
    return;
}

char cUserChoice = ReadOperator("Enter the requied operator: ");
double result = 0;
switch (cUserChoice)
{
    case '+':
        result= Addtion(nFirstNumber, nSecondNumber);
        break;
    case '-':
        result = Substraction(nFirstNumber, nSecondNumber);
        break;
    case '*':
        result = Multiply(nFirstNumber, nSecondNumber);
        break;
    case '/':
        result = Divide(nFirstNumber, nSecondNumber);
        break;
}
PrintMessage($"the result is : {result}");