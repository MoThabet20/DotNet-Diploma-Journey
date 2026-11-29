namespace IndexerExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            IPAddress oIPAddress =new IPAddress(192,168,1,10);
            Console.WriteLine(oIPAddress.ToString());
            Console.WriteLine(oIPAddress[3].ToString());
            Console.WriteLine(oIPAddress[false]);

        }
    }
}
