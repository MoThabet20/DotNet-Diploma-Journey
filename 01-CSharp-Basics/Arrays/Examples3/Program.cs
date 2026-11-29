
int[] Numbers = new int[] { 5, 3, 4, 6, 8, 5, 3, 5 };
int nCount = 0;
for (int i = 0; i < Numbers.Length; i++)
{
    nCount = 0;
    foreach (int currentNumber in Numbers)
    {

        if (currentNumber == Numbers[i])
            nCount++;
    }
    if (nCount > 1)
    {
        Console.WriteLine($"The element #{i + 1}: {Numbers[i]}");
        Console.WriteLine($"Duplicatuion found in {Numbers[i]} count is: {nCount} ");
        Console.WriteLine("*****************************");
    }
    
}

