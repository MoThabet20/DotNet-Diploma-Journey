
namespace AnotherExample
{
    internal class Program
    {
        static void PrintMessage(string message)
        {
            PrintMessage("*************************");
            PrintMessage(message);
            PrintMessage("*************************");
        }

        static void ReverseArray(int[] array)
        {
            Array.Reverse(array);


        }

        static void Main(string[] args)
        {
            //read student number
            // loop on the student ,
            // in each student 1- read name 2- read subject number
            //loop on subject num ,read grade
            // for each student:
            // if the average of grades > 50 pass else fail



            //PrintMessage("Welcome in Student grade App");

            //PrintMessage("Please Enter the student number: ");

            //int nCount = 0;
            //bool bIsValid = int.TryParse(Console.ReadLine(), out nCount);

            //string[] studentName = new string[nCount];
            //int nSubjectNumber = 0;
            //int nTotalGrades = 0;

            //for (int i = 0; i < nCount; i++)
            //{
            //    PrintMessage($"Enter your name student #{i + 1}:");
            //    studentName[i] = Console.ReadLine();

            //    PrintMessage($"Enter a number of subject for student #{i + 1}");
            //    nSubjectNumber = Convert.ToInt32(Console.ReadLine());

            //    for (int j = 0; j < nSubjectNumber; j++)
            //    {
            //        PrintMessage($"Enter grade #{j+1}:");
            //        nTotalGrades += Convert.ToInt32(Console.ReadLine());
            //    }
            //    double avg = nTotalGrades/ nSubjectNumber;
            //    if (avg > 50)
            //        PrintMessage($"Congratulation {studentName[i]} ");
            //    else PrintMessage($"Sorry {studentName[i]}, hard luck in the next");
            //}
            var x = 5;
            x = "fds";

            //int[] arr = { 1, 2, 3, 4, 5 };
            //ReverseArray(arr);
            //Console.WriteLine(string.Join(",", arr));
        }
         
        }
}
