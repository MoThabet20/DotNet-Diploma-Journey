// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

string ds1 = "Hello I Love Csharp ";
Console.WriteLine(Convert.ToChar((ds1.IndexOf('I') - ds1.IndexOf('l')) * ds1.IndexOf('p')));
Console.WriteLine("----------------------");
Console.WriteLine(Convert.ToChar(72));


string s1 = " Cshr ";
string s2 = s1.Insert(3, " a ");
string s3 = s2.Insert(5, " p ");
for (int i = 0; i < s3.Length; i++)
    Console.WriteLine(s3[i]);
Console.ReadLine();