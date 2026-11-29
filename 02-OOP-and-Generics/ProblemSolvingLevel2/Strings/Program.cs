
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace Strings
{
    internal class Program
    {
        static void PrintString(string s)
        {
            Console.WriteLine("********string output*********");
            Console.WriteLine(s);
            Console.WriteLine("------------------------------");
        }
        static void PrintArray(string[] arr)
        {
            Console.WriteLine($"Array Itemns:  ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"{arr[i]}  ");
            }
            Console.WriteLine();
        }
        static int IsValidNumber(string message)
        {
            Console.WriteLine(message);
            int num;
            bool isValid = int.TryParse(Console.ReadLine(), out num);
            if (!isValid)
            {
                Console.WriteLine("Please enter a valid choice");
                return -1;
            }
            return num;
        }

        static bool ReadQuestion(string filedName, out string sAnswer)
        {
            sAnswer = string.Empty;
            Console.WriteLine($" {filedName} press yes or no");
            string sChoice = Console.ReadLine();
            if (!sChoice.Equals("yes", StringComparison.OrdinalIgnoreCase)
                && !sChoice.Equals("no", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Enter a valid Answer..");
                return false;
            }

            sAnswer = sChoice;
            return true;
        }
        static void Main(string[] args)
        {
            bool bIsWorking = true;
            while (bIsWorking)
            {
                Console.WriteLine("Welcome in String operations app");
                Console.WriteLine("waht do you want to do: \n 1- ReplaceCharacter\t2-Concat\t" +
                    "3-Remove all spaces\n4-Trim a string\t5-Split string into Words" +
                    "\t6-Get Longest Word\n7-Encrypt\t8-Decrypt");
                Console.WriteLine("------------------------------------------");
                SelectProgram();
                string sChoice = string.Empty;
                bool isValid = ReadQuestion("Are you want to continue", out sChoice);
                bIsWorking = (sChoice == "yes");
                Console.Clear();
            }
        }

        static void SelectProgram()
        {
            switch (IsValidNumber("Enter a valid choice"))
            {
                case 1:
                    PrintString(ReplaceCharacterUsingStringBuilder());
                    break;
                case 2:
                    PrintString(Concat());
                    break;
                case 3:
                    PrintString(RemoveAllSpaces());
                    break;
                case 4:
                    PrintString(TrimString());
                    break;
                case 5:
                    PrintArray(SplitStringIntoWords());
                    break;
                case 6:
                    PrintString(GetLongestWord());
                    break;
                case 7:
                    PrintString(Encrypt());
                    break;
                case 8:
                    PrintString(Decrypt());
                    break;
                default:
                    Console.WriteLine("Not found your choice");
                    break;
            }
        }

        static char InputCharcter(string message)
        {
            char cInput;
            Console.WriteLine(message);
            bool isValid = char.TryParse(Console.ReadLine(), out cInput);
            while (!isValid)
            {
                Console.WriteLine("Enter a valid character please...");
            }
            return cInput;
        }
        static char[] ReplaceCharacter()
        {
            Console.WriteLine("Enter a sentence you want to edit..");
            string sentence = Console.ReadLine();
            if (string.IsNullOrEmpty(sentence))
                return Array.Empty<char>();
            char[] newString = new char[sentence.Length];

            char cInput, cReplace;
            cInput = InputCharcter("Enter the character you want to repalce it");
            cReplace = InputCharcter("Enter the character you want to add it");

            for (int i = 0; i < sentence.Length; i++)
            {
                if (sentence[i] == cInput)
                    newString[i] = cReplace;
                else
                    newString[i] = sentence[i];
            }

            return newString;
        }
        static string ReplaceCharacterUsingStringBuilder()
        {
            Console.WriteLine("Enter a sentence you want to edit..");
            string sentence = Console.ReadLine(); ;
            //StringBuilder sb = new StringBuilder();
            StringBuilder sb = new StringBuilder();
            char cInput, cReplace;
            cInput = InputCharcter("Enter the character you want to repalce it");
            cReplace = InputCharcter("Enter the character you want to add it");

            foreach (var item in sentence)
            {
                if (item == cInput)
                    sb.Append(cReplace);
                else
                    sb.Append(item);
            }
            return sb.ToString();

        }
        static string InputString(string message)
        {
            Console.WriteLine(message);
            string input = Console.ReadLine();
            if (input == null)
            {
                Console.WriteLine("please, Enter a valid input..");
                return null;
            }
            return input;
        }
        static string Concat()
        {
            string str1 = InputString("Enter the first sentence..."),
                str2 = InputString("Enter the second sentence...");

            StringBuilder sb = new StringBuilder();
            foreach (var item in str1)
            {
                sb.Append(item);
            }
            foreach (var item in str2)
            {
                sb.Append(item);
            }
            return sb.ToString();
        }
        static string RemoveAllSpaces()
        {
            string sentence = InputString("Enter the origanal sentence...");
            StringBuilder sb = new StringBuilder();

            foreach (var item in sentence)
            {
                if (item != ' ')
                    sb.Append(item);
            }
            return sb.ToString();
        }

        static string TrimString()
        {
            string sentence = InputString("Enter the origanal sentence...");
            StringBuilder sb = new StringBuilder();

            int startIndex = 0, endIndex = 0;
            for (int i = 0; i < sentence.Length; i++)
            {
                if (sentence[i] != ' ')
                {
                    startIndex = i;
                    break;
                }
            }
            for (int i = sentence.Length - 1; i >= 0; i--)
            {
                if (sentence[i] != ' ')
                {
                    endIndex = i;
                    break;
                }
            }

            for (int i = startIndex; i <= endIndex; i++)
            {
                sb.Append(sentence[i]);
            }
            return sb.ToString();
        }

        static string[] SplitStringIntoWords()
        {

            string TrimedSentence = TrimString();
            int countWords = 0, indexWords = 0; ;
            foreach (var item in TrimedSentence)
            {
                if (item == ' ')
                    countWords++;
            }
            string[] words = new string[countWords + 1];


            StringBuilder sb = new StringBuilder();
            foreach (char c in TrimedSentence)
            {
                if (c == ' ')
                {
                    words[indexWords] = sb.ToString();
                    indexWords++;
                    sb.Clear();
                    continue;
                }
                sb.Append(c);
            }
            words[indexWords] = sb.ToString();

            return words;
        }

        static string GetLongestWord()
        {
            string[] words = SplitStringIntoWords();

            if (words == null || words.Length == 0)
                return null;

            string longestWord = "";

            foreach (string word in words)
            {
                if (!string.IsNullOrEmpty(word) && word.Length > longestWord.Length)
                    longestWord = word;

            }
            return longestWord;
        }

        static string Encrypt()
        {
            string input = TrimString();
            StringBuilder stringBuilder = new StringBuilder();

            foreach (char c in input)
            {
                if (!char.IsLetter(c))
                {
                    stringBuilder.Append(c);
                    continue;
                }
                stringBuilder.Append(Shift(c,3));
            }

            return stringBuilder.ToString();
        }

        static string Decrypt()
        {
            string input = TrimString();
            StringBuilder stringBuilder = new StringBuilder();

            foreach (char c in input)
            {
                if (!char.IsLetter(c))
                {
                    stringBuilder.Append(c);
                    continue;
                }
                stringBuilder.Append(Shift(c, -3));
            }

            return stringBuilder.ToString();
        }

        static char Shift(char c, int shiftCount)
        {
            int baseValue = (char.IsUpper(c) ? 'A' : 'a');
            int nextChar = ((c - baseValue + shiftCount) % 26)+baseValue;

            return (char)nextChar;
            
        }
    }
}
