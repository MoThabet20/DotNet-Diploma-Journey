using System.Text;

namespace miniProject
{
    internal class Program 
    {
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
        static void PrintArray(int[] arr)
        {
            Console.WriteLine($"Array Itemns:  ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"{arr[i]}  ");
            }
            Console.WriteLine();
        }

        static bool IsItemFound(int element, int[] items)
        {
            foreach (var item in items)
            {
                if (item == element)
                    return true;
            }
            return false;
        }

        static int[] InputArray()
        {
            int length = IsValidNumber("Enter the length of Array");
            int[] array = new int[length];

            for (int i = 0; i < length; i++)
            {
                Console.WriteLine();
                array[i] = IsValidNumber($"Enter Element #{i + 1}");
            }
            return array;
        }

        static void CopyFromStart(int[] arrFrom, int[] arrTo,
            int length, int startPosition = 0)
        {
            for (int i = 0; i < length; i++)
            {
                arrTo[startPosition] = arrFrom[i];
                startPosition++;
            }

        }

        static void CopyFromPosition(int[] arrFrom, int[] arrTo,
            int length, int position, int startPosition = 0)
        {
            for (int i = position; i < length; i++)
            {
                arrTo[startPosition] = arrFrom[i];
                startPosition++;
            }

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
                Console.WriteLine("Welcome in Array operations app");
                Console.WriteLine("waht do you want to do: \n 1- Merge\t2-Reverse" +
                    "\t3-Difference between 2 arrays\n 4-Find Union" +
                    "\t5-Intersection between 2 arrays\t 6-IsArrayAscending\n" +
                    "7-Remove an element\t8-Insert an element\t9-Rotate an array\n" +
                    "10-ReplaceCharacter");
                Console.WriteLine("------------------------------------------");
                Selectprogram();
                string sChoice = string.Empty;
                bool isValid = ReadQuestion("Are you want to continue", out sChoice);
                bIsWorking = (sChoice == "yes");
                Console.Clear();
            }

        }

        static void Selectprogram()
        {
            switch (IsValidNumber("Select your choice:"))
            {
                case 1:
                    PrintArray(MergeTwoArrays());
                    break;
                case 2:
                    PrintArray(ReverseArray());
                    break;
                case 3:
                    PrintArray(FindDiffrence());
                    break;
                case 4:
                    PrintArray(findUnion());
                    break;
                case 5:
                    PrintArray(FindIntersection());
                    break;
                case 6:
                    Console.WriteLine(IsArrayAscending());
                    break;
                case 7:
                    PrintArray(RemoveElement());
                    break;
                case 8:
                    PrintArray(InsertElement());
                    break;
                case 9:
                    PrintArray(RotateArray());
                    break;
                case 10:

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
        static int[] MergeTwoArrays()
        {

            int[] arrOne = InputArray();
            int[] arrTwo = InputArray();

            int[] result = new int[arrOne.Length + arrTwo.Length];

            CopyFromStart(arrOne, result, arrOne.Length);
            CopyFromStart(arrTwo, result, arrTwo.Length, arrOne.Length);

            return result;
        }

        static int[] ReverseArray()
        {
            int[] orignalArr = InputArray();
            int[] reversed = new int[orignalArr.Length];
            int nCount = orignalArr.Length;
            for (int i = 0; i < orignalArr.Length; i++)
            {
                reversed[i] = orignalArr[nCount - 1];
                nCount--;

            }
            return reversed;
        }

        static int[] FindDiffrence()
        {
            int[] set1 = InputArray();
            int[] set2 = InputArray();
            int[] difference = new int[set1.Length];
            int ncount = 0;
            for (int i = 0; i < set1.Length; i++)
            {
                if (!IsItemFound(set1[i], set2))
                {
                    difference[ncount] = set1[i];
                    ncount++;
                }
            }
            return difference;
        }

        static int[] findUnion()
        {
            int[] set1 = InputArray();
            int[] set2 = InputArray();
            int[] union = new int[set1.Length + set2.Length];
            int ncount = 0;
            for (int i = 0; i < set1.Length; i++)
            {
                if (!IsItemFound(set1[i], set2))
                {
                    union[ncount] = set1[i];
                    ncount++;
                }
            }
            for (int i = 0; i < set2.Length; i++)
            {
                union[ncount] = set2[i];
                ncount++;
            }
            int[] result = new int[ncount];
            for (int i = 0; i < ncount; i++)
            {
                result[i] = union[i];
            }
            return result;
        }

        static int[] FindIntersection()
        {
            int[] set1 = InputArray();
            int[] set2 = InputArray();
            int ncount = 0;
            int[] intersection = new int[set1.Length];

            for (int i = 0; i < set1.Length; i++)
            {
                if (IsItemFound(set1[i], set2))
                {
                    intersection[ncount] = set1[i];
                    ncount++;
                }
            }
            return intersection;
        }

        static bool IsArrayAscending()
        {
            int[] arr = InputArray();
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < arr[i - 1])
                    return false;
            }
            return true;
        }

        static int[] RemoveElement()
        {
            int[] array = InputArray();
            if (array == null || array.Length == 0)
            {
                throw new IndexOutOfRangeException("index");
            }
            int index = IsValidNumber("What is the index you want to remove");
            for (int i = index; i < array.Length - 1; i++)
            {
                array[i] = array[i + 1];
            }
            array[array.Length - 1] = 0;
            return array;
        }

        static int[] InsertElement()
        {
            int[] orignalArray = InputArray();
            int index = IsValidNumber("Enter the position that you want to add: ");
            int value = IsValidNumber("Enter the value that you want to add: ");
            int[] insertedArr = new int[orignalArray.Length + 1];
            CopyFromStart(orignalArray, insertedArr, orignalArray.Length);

            for (int i = insertedArr.Length - 1; i > index; i--)
            {
                insertedArr[i] = insertedArr[i - 1];

            }
            insertedArr[index] = value;
            return insertedArr;

        }

        static int[] RotateArray()
        {
            int[] orignalArray = InputArray();
            int index = IsValidNumber("Enter the position you want to rotate");

            int[] rotatedArr = new int[orignalArray.Length];

            CopyFromPosition(orignalArray, rotatedArr, orignalArray.Length, index,0);

            CopyFromStart(orignalArray, rotatedArr, index, orignalArray.Length-index);
            //int count =0;
            //for (int i = 0; i < index; i++)
            //{
            //    rotatedArr[count] = orignalArray[i];
            //    count++;
            //}
            return rotatedArr;

        }

       


    }
}
