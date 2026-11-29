namespace EventTimerExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ThabetTimer oThabetTimer = new ThabetTimer(10);
            oThabetTimer.TickEvent += TickRemain;
            oThabetTimer.TickEnd += TickEnded;
            oThabetTimer.Start();
        }

        static void TickRemain(int remaining)
        {
            Console.WriteLine(remaining);
        }

        static void TickEnded()
        {
            Console.WriteLine("Process Finished...");
        }
    }
}
