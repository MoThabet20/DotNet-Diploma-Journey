PrintMessage("Welcome in Duplication Found App");
int[] nNumbers = new int[4];
ReadArray(nNumbers);
void PrintMessage(string message)
{
    Console.WriteLine("*************************");
    Console.WriteLine(message);
    Console.WriteLine("*************************");
}

void ReadArray(int[]values)
{
    PrintMessage("Enter the array numbers: ");
    bool bIsInteger=false;
    for (int i = 0; i < values.Length; i++)
    {
        bIsInteger=ValidInputNumber(out values[i]);
        if (!bIsInteger) return;
    }
}

bool ValidInputNumber(out int number)
{
    bool bIsConverted = int.TryParse(Console.ReadLine(), out number);
    return bIsConverted;
}