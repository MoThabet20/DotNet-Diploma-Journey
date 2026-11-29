namespace mergeTwoArrays
{
    internal class Program
    {
        static void PrintArray(int[] arr, string name)
        {
            Console.Write($"{name} items: ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"{arr[i]} ");
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            int[] arr1 = { 1, 2, 3 };
            int[] arr2 = { 4, 5 };

            int[] merged = MergeTwoArraysFromStart(arr1, arr2);
            int[] customMerged = MergeTwoArraysFromStart(arr1,2, arr2,1);
            int[] mergedFromEnd = MergeTwoArraysReversed(arr1, arr2);
            PrintArray(arr1, "myArray1");
            PrintArray(arr2, "myArray2");
            PrintArray(merged, "Merged Array");
            PrintArray(customMerged, "Custom merge Array");
            PrintArray(mergedFromEnd, "Merged from end:");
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

        static void CopyFromEnd(int[]arrFrom,int[] arrTo,int length,int startPosition)
        {
            
            for (int i = length-1; i >=0; i--)
            {
                arrTo[startPosition]=arrFrom[i];
                startPosition++;
            }
        }

        static int[] MergeTwoArraysReversed(int[] arr1, int[] arr2)
        {
            int[] MergedArray = new int[arr1.Length + arr2.Length];

            CopyFromEnd(arr1, MergedArray, arr1.Length,0);

            CopyFromEnd(arr2, MergedArray, arr2.Length, arr1.Length);
            return MergedArray;
        }

        static int[] MergeTwoArraysFromStart(int[] arr1, int[] arr2)
        {
            int[] MergedArray = new int[arr1.Length + arr2.Length];

            CopyFromStart(arr1, MergedArray, arr1.Length);

            CopyFromStart(arr2, MergedArray, arr2.Length, arr1.Length);
            return MergedArray;
        }

        static int[] MergeTwoArraysFromStart(int[] arr1,int arr1Length, int[] arr2, int arr2Length)
        {
            int[] MergedArray = new int[arr1Length+arr2Length];

            CopyFromStart(arr1, MergedArray, arr1Length);

            CopyFromStart(arr2, MergedArray, arr2Length, arr1Length);
            return MergedArray;
        }

        //static int[] MergeTwoArrays(int[] arr1, int[] arr2)
        //{
        //    int[] MergedArray = new int[arr1.Length + arr2.Length];
        //    //for (int i = 0; i < arr1.Length; i++)
        //    //{
        //    //    MergedArray[i] = arr1[i];
        //    //}
        //    CopyFromStart(arr1, MergedArray, arr1.Length);
        //    //int nCount = arr1.Length;
        //    //for (int i = 0; i < arr2.Length; i++)
        //    //{
        //    //    MergedArray[nCount] = arr2[i];
        //    //    nCount++;
        //    //}
        //    CopyFromStart(arr2, MergedArray, arr2.Length, arr1.Length);
        //    return MergedArray;
        //}

        //static int[] CopyFromEnd(int[]arr , int[] arr2)
        //{

        //}


    }
}
