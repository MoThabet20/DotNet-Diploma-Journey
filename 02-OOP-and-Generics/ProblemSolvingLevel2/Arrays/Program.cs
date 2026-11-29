namespace Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Hello, World!");
            int[] originalArray = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            //CopiedArray(originalArray);

            //int[] halfArray = CopiedHalfArray(originalArray);
            //for (int i = 0; i < halfArray.Length; i++)
            //{
            //    Console.WriteLine(halfArray[i]);
            //}

            //int [] result= CopiedEndArray(originalArray);
            //for(int i = 0;i < result.Length;i++)
            //{
            //    Console.WriteLine(result[i]);
            //}

            int[] result = CopySpeseficItems(originalArray);
            Console.WriteLine("********************");

            Console.Write($"Results: ");
            for (int i = 0; i < result.Length; i++)
            {
                Console.Write($"{result[i]} ");
            }
            Console.WriteLine();
            Console.WriteLine("*********************");
        }

        static void CopiedArray(int[] array)
        {

            int[] copiedArray = new int[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                copiedArray[i] = array[i];
            }
            Console.WriteLine("Copied Array:");
            for (int i = 0; i < copiedArray.Length; i++)
            {
                Console.Write($"{copiedArray[i]}, ");
            }
            Console.WriteLine();
        }

        static int[] CopiedHalfArray(int[] array)
        {
            int[] copiedArray = null;
            if (array.Length % 2 == 0)
                copiedArray = new int[array.Length / 2];
            else 
                copiedArray = new int[(array.Length / 2)+1];

            Console.WriteLine("Copied Half Array:");
            for (int i = 0; i < copiedArray.Length; i++)
            {
                copiedArray[i] = array[i];
            }

            return copiedArray;
        }

        static int[] CopiedEndArray(int[] array)
        {
            int nArrayLength=0;
            if (array.Length % 2 == 0)
                nArrayLength = array.Length / 2;
            else
                nArrayLength = (array.Length / 2) + 1;

            int[] copyEnd= new int[nArrayLength];
            Console.WriteLine("Copied End Array:");
            int nCount = 0;
            for (int i = array.Length-1; i >= array.Length - nArrayLength; i--)
            {
                copyEnd[nCount] = array[i];
                nCount++;
            }

            return copyEnd;
        }


        static int[] CopySpeseficItems(int[] array)
        {
            Console.WriteLine("Enter the start point to copy: ");
            int nStart =Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the max: ");
            int nMax = Convert.ToInt32(Console.ReadLine());
            int[] CopiedSpecArray = new int[nMax];
            for (int i = 0;i < nMax;i++)
            {
                CopiedSpecArray[i] = array[nStart - 1];
                nStart++;
            }
            return CopiedSpecArray;
        }

        static int[] CopyStartEndItems(int[] array)
        {
            int[] CopiedSpecArray = new int[4];
            for (int i = 0; i < 2; i++)
            {
                CopiedSpecArray[i] = array[i];
            }

            for (int i = array.Length-1; i >= array.Length-2; i--)
            {
                CopiedSpecArray[i] = array[i];
            }
            return CopiedSpecArray;
        }
    }
}
