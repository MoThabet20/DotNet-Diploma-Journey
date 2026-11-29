// See https://aka.ms/new-console-template for more information
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("Hello, World!");

int[] Numbers = new int[8] { 10, 3, 4, 6, 8, 9, 3, 5 };

int[] nReversedArr = new int[8];

for (int i = 0; i < nReversedArr.Length; i++)
{
  
        nReversedArr[i] = Numbers[Numbers.Length-i-1];
}

Console.WriteLine("The origianl array: ");
for (int i = 0; i < Numbers.Length; i++)
    Console.WriteLine($"Element #{i + 1} is: {Numbers  [i]}");
Console.WriteLine("----------------------------------");
for (int i = 0; i < nReversedArr.Length; i++)
    Console.WriteLine($"Element #{i+1} is: {nReversedArr[i]}");
