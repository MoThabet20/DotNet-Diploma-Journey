int[] Numbers = new int[4];

int element = 0;
bool bIsvalid = false;

for (int i = 0; i < Numbers.Length; i++)
{
    Console.WriteLine($"please enter element {i+1}:");
    bIsvalid= int.TryParse(Console.ReadLine(), out element);
    Numbers[i] = element;
}

Console.WriteLine("*************************************");
Console.WriteLine("Print Numbers:- ");
for (int i = 0;i < Numbers.Length;i++)
{
    Console.WriteLine($"Number{i+1} is: "+Numbers[i]);
    Console.WriteLine("        ----------------------        ");
}
Console.WriteLine("*************************************");
Console.WriteLine("print even elements ");
for (int i = 0; i < Numbers.Length; i++)
{
    //if (Numbers[i] % 2 == 0)
    //{
    //    Console.WriteLine($"Number{i + 1} is: " + Numbers[i]);
    //    Console.WriteLine("        ----------------------        ");
    //}

    //we can also use Continue keyword
    if (Numbers[i] % 2 == 1)
        continue;
    
    Console.WriteLine($"Number{i + 1} is: " + Numbers[i]);
    Console.WriteLine("        ----------------------        ");


}

Console.WriteLine("*************************************");
Console.WriteLine("print elements * 2");
for (int i = 0; i < Numbers.Length; i++)
{
    Numbers[i] *= 2;
    Console.WriteLine($"Number{i + 1} is: " + Numbers[i]);
    Console.WriteLine("        ----------------------        ");
}



