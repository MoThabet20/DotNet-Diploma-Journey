// See https://aka.ms/new-console-template for more information

#region palindrome Example by using reverse method
/*
Console.WriteLine("Hello, World!");
Console.WriteLine("Enter the string:.......");
string s1 = Console.ReadLine().ToLower();
char [] s1Array = s1.ToArray();
char[] reversedArray = s1Array.Reverse().ToArray();
bool isPalindromses =true;
for (int i = 0; i < s1Array.Length; i++)
{
    if (s1Array[i] != reversedArray[i])
    {
        isPalindromses = false;
        Console.WriteLine("Not Palindrome");
        return;
    }
   
}
Console.WriteLine("Palindrome");
 */
#endregion

//to enhance the performance, the memory space and time complextiy 
#region palindrome Example by using two counters
//Console.WriteLine("Enter the string:.......");
//string s1 = Console.ReadLine().ToLower();
//int nLeftCount = 0;
//int nRightCount = s1.Length-1;
//while (nLeftCount < nRightCount)
//{
//    if (s1[nLeftCount] != s1[nRightCount])
//    {
//        Console.WriteLine("Not palindrome");
//        return;
//    }
//    nLeftCount++;
//    nRightCount--;
//}
//Console.WriteLine("Palindrome");
#endregion