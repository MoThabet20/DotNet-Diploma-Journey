// See https://aka.ms/new-console-template for more information
#region student grade
/*
Console.WriteLine("Hello,our students");
Console.WriteLine("Enter your grade: ");
double dGrade = double.Parse(Console.ReadLine());

if (dGrade>=85)
{
    Console.WriteLine("Excellent");
}
else if (dGrade < 85&& dGrade>=75)
{
    Console.WriteLine("Very Good..");
}
else if (dGrade < 75 && dGrade >= 65)
{
    Console.WriteLine("Good..");
}
else if (dGrade < 65 && dGrade >= 50)
{
    Console.WriteLine("Pass..");
}
else if (dGrade <50 && dGrade>0)
{
    Console.WriteLine("Failed");
}
else
{
    Console.WriteLine("Please,Enter positive number");
}
*/
#endregion

//welcome message
//Console.WriteLine("Welcome in taxes program");
// ask an user to enter his salary ang his type
//Console.WriteLine("Pleas enter your Income");
//double dIncome = Convert.ToDouble(Console.ReadLine());

//check if he is an employee&& his salary>10000 ,then taxes is 1000

//Console.WriteLine("Enter your type : 1-Employeee, 2-Businees man");
//int nType = int.Parse(Console.ReadLine());


//if (nType == 1 && dIncome > 10000)
//    Console.WriteLine($"taxes: {1000}EP");
//else if (nType == 2 && dIncome > 10000)
//    Console.WriteLine($"taxes for you: {dIncome * 20 / 100}EP");
//else
//    Console.WriteLine("No taxes for you");

#region short-Hand-if
//string message = (nType == 1 && dIncome > 10000) ? $"taxes: {1000}EP" :
//                (nType == 2 && dIncome > 10000) ? $"taxes for you: {dIncome * 20 / 100}EP"
//                : "No taxes for you";
//Console.WriteLine(message);
#endregion

#region Number Classification
//Console.WriteLine("Enter a valid number to process:......");
//double dNumber = 0;
//bool isConverted = double.TryParse(Console.ReadLine(), out dNumber);

//if(isConverted)
//{
//    if (dNumber > 0)
//        Console.WriteLine("Greater than zero");
//    else if (dNumber < 0)
//        Console.WriteLine("Less than zero");
//    else
//        Console.WriteLine("Equal to zero");
//}
//else
//    Console.WriteLine("Please enter a valid number");

//Optmization for this code 
//if (!isConverted)
//{
//    Console.WriteLine("please enter a valid number");
//    return;
//}
//if (dNumber > 0)
//    Console.WriteLine("Greater than zero");
//else if (dNumber < 0)
//    Console.WriteLine("Less than zero");
//else
//    Console.WriteLine("Equal to zero");



#endregion

#region Compare between three numbers

//Compare between three numbers

//ask a user to enter valid numbers
//Console.WriteLine("Please Enter a valid numbers:.......");
//double dnumber1 = 0, dnumber2 = 0, dnumber3 = 0;
//bool isConverted1= double.TryParse(Console.ReadLine(), out dnumber1);
//bool isConverted2=double.TryParse(Console.ReadLine(), out dnumber2);
//bool isConverted3 = double.TryParse(Console.ReadLine(), out dnumber3);

//if(!(isConverted1&isConverted2&isConverted3))
//{
//    Console.WriteLine("please enter a valid numbers");
//    return;
//}
//if (dnumber1 > dnumber2 && dnumber1 > dnumber3)
//    Console.WriteLine("NUmber1...");
//else if (dnumber2 > dnumber3 && dnumber2 > dnumber1)
//    Console.WriteLine("Number2...");
//else if (dnumber3 > dnumber1 && dnumber3 > dnumber2)
//    Console.WriteLine("Number3...");

//if not valid ,break the program
#endregion

#region check if the character is UPPER or not
//Console.WriteLine("Hello,my bro...");
//Console.WriteLine("Enter the character: .....");
//char character = '\0';
//bool isConverted =char.TryParse(Console.ReadLine(), out character);
//if(!isConverted)
//{
//    Console.WriteLine("please enter a valid value...");
//    return;
//}
//bool isUpper = char.IsUpper(character);
//if (char.IsUpper(character))
//    Console.WriteLine("Character is Upper..");
//else
//    Console.WriteLine("Character is Lower..");

//for optmization
//string messge = char.IsUpper(character) ? "Character is Upper.." : 
//    "Character is Lower..";
//Console.WriteLine(messge);
#endregion

#region Switch Case
//Console.WriteLine("Enter your choice:-----______----- ");
//int nUserChoice = Convert.ToInt32(Console.ReadLine());
//switch (nUserChoice)
//{
//    case 0:
//        Console.WriteLine("Welcome");
//        break;
//    case 1:
//        Console.WriteLine("ENter your genger");
//        break;
//    default:
//        Console.WriteLine("We Love Egypt");
//        break;
//}

#endregion

#region Calculator App
//Console.WriteLine("Welcome in a Calculator App");
//Console.WriteLine("------------------------------");
//Console.WriteLine("Please enter the first number");
//double dFirstNumber = 0, dSecondNumber = 0;
//bool isValidN1 = double.TryParse(Console.ReadLine(), out dFirstNumber);
//if(!isValidN1)
//{
//    Console.WriteLine("Ooooops,Enter a valid number..");
//    return;
//}
//Console.WriteLine("Please enter the Second number");
//bool isValidN2 = double.TryParse(Console.ReadLine(), out dSecondNumber);
//if (!isValidN2)
//{
//    Console.WriteLine("Ooooops,Enter a valid number..");
//    return;
//}
//char calOperator = '\0';
//Console.WriteLine("Enter the operator:..");
//bool isValidSign = char.TryParse(Console.ReadLine(), out calOperator);

//if(!(calOperator=='+'|| calOperator == '-'||
//    calOperator == '*'|| calOperator == '/'))
//{
//    Console.WriteLine("Updating app for more operators");
//    return;
//}
//double result = 0;
//switch (calOperator)
//{
//    case '+':
//        result = dFirstNumber + dSecondNumber;
//        break;
//    case '-':
//        result = dFirstNumber - dSecondNumber;
//        break;
//    case '*':
//        result = dFirstNumber * dSecondNumber;
//        break;
//    case '/':
//        result = dFirstNumber / dSecondNumber;
//        break;
//}
//Console.WriteLine($"Calculation is: {result}");
#endregion

#region While Loop
//bool bCheck = true;
//int nCounter = 0;
//int nUserLimit = 0;
//char cUserChoice = '\0';
//bool bUserChoice = false;
//bool bUserLimitReached = false;

//while (bCheck)
//{
//    Console.WriteLine("Please enter user limit...");
//    bUserLimitReached = int.TryParse(Console.ReadLine(), out nUserLimit);
//    while (nCounter < nUserLimit)
//    {
//        Console.WriteLine("Hello, World");
//        nCounter++;
//    }
//    nCounter = 0;
//    Console.WriteLine("to close press y ,to continue press n");
//    bUserChoice = char.TryParse(Console.ReadLine(), out cUserChoice);
//    if (cUserChoice == 'y')
//        bCheck = false;


//}
//Console.WriteLine("outside the loop");

#endregion


#region for loop Examples
/* Example1   
Console.WriteLine("Welcome in the app...");
Console.WriteLine("pleasr enter the limit: ");
int count = Convert.ToInt32(Console.ReadLine());
int nEvenSum = 0;
int nOddSum = 0;
int nSum = 0;

for (int i = count; i >=1; i--)
{
    nSum += i;
    if(i%2==0) nEvenSum+=i;
    else  nOddSum+=i;
}
Console.WriteLine("the Total sum: "+nSum);
Console.WriteLine("the EvenSum: " + nEvenSum);
Console.WriteLine("the OddSum: " + nOddSum);
*/

//Console.WriteLine("Welcome in the app...");
//Console.WriteLine("pleasr enter the limit: ");
//int count = Convert.ToInt32(Console.ReadLine());

//for (int i = 1; i <= count; i++)
//{
//    for (int j = 1; j <= i; j++)
//    {
//        Console.Write('*');
//    }
//    Console.WriteLine();
//}

//int i = 2, j = i;
//if (Convert.ToBoolean(((i | j & 5) & (j - 25 * 1))))
//    Console.WriteLine(1);
//else
//    Console.WriteLine(0);

int i, j, id = 0;
switch(id)
{
    case i: Console.WriteLine();
            break;
    case j: Console.WriteLine();
            break;
}
#endregion






