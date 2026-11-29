
Console.WriteLine("please enter the numbers of elements");
int arrLimit = Convert.ToInt32(Console.ReadLine());

int [] Numbers = new int[arrLimit];

for (int i = 0; i < Numbers.Length; i++)
{
    Console.WriteLine($"Please enter element #{i+1}: ");
    Numbers[i]= Convert.ToInt32(Console.ReadLine());
}
//Console.WriteLine($"The max value is: "+Numbers.Max());
int nMaxValue = 0;
for (int i = 0; i <Numbers.Length; i++)
{
    if (Numbers[i]> nMaxValue)
        nMaxValue = Numbers[i];
    else
        continue;
}
Console.WriteLine($"The max value is: " + nMaxValue);
