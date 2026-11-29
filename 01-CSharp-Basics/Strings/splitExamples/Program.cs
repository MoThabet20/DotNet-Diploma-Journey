// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
string word = "1-5/2-7/3-9#1-3/2-8/3-8#1-5/2-8/3-8";
//split word to students
string[] students = word.Split('#');
string[][] subjects =new string [students.Length][];
for (int i = 0; i < students.Length; i++)
{
    subjects[i] = students[i].Split('/');
}
for (int i = 0; i < subjects.Length; i++)
{
    Console.WriteLine("-------------------");
    Console.WriteLine($"this is student number{i+1}");
    for (int j = 0; j < subjects.Length; j++)
    {
        Console.WriteLine($"Subject {j+1} = {subjects[i][j]}");
    }
}
 

