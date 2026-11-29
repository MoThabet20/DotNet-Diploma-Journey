// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
string phrase = "a developer can work under pressuer for all times";
//to make changes in the string --> convert it to arr of chars
var charcter = phrase.ToArray();

foreach (var c in charcter)
{
    if(c==' ')
        Console.WriteLine("Space found..");
}
int nIndex = phrase.IndexOf('k');
Console.WriteLine(nIndex);

int nLastIndex = phrase.LastIndexOf('a');
Console.WriteLine(nLastIndex);

bool isFound = phrase.Contains("times");
Console.WriteLine(isFound);

bool bEndWith = phrase.EndsWith('.');
Console.WriteLine(bEndWith);

bool bStartWith = phrase.StartsWith('a');
Console.WriteLine(bStartWith);

phrase=phrase.Replace(' ', '*');
Console.WriteLine(phrase);

string[] phraseArray=phrase.Split('*');
 Console.WriteLine(phraseArray[5]);

int nIndexOf = phrase.IndexOf('l');
int nIndexOf2 = phrase.IndexOf('p');
string sNewPhrase = phrase.Substring(nIndexOf);
Console.WriteLine(sNewPhrase);