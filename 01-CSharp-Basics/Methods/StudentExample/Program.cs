Console.WriteLine("Welcome in AverageGrade App");
double[]grades = new double[3];
double dGrade = 0;
for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"Enter Grade for subject #{i+1}");
    bool bIsConverted = double.TryParse(Console.ReadLine(),out dGrade);
    grades[i] = dGrade;
}
double dSum = 0;
for (int i = 0; i < 3; i++)
{
    dSum += grades[i]; 
//    if (grades[i] >= 50)
//        Console.WriteLine($"subject #{i+1}: Pass");
//    else
//        Console.WriteLine($"subject #{i + 1}:Fail");
}

if ((dSum / 3) > 50)
    Console.WriteLine("Pass");
else Console.WriteLine("Fail");