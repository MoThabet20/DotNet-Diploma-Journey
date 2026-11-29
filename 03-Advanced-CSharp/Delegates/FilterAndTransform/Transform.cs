namespace FilterAndTransform
{
    public class Transform
    {
        // public Func<int,int> transformAction { get; set; }
        public Transform()
        {
            //       Console.WriteLine("Which you prefer to transform:\n1)Double Numbers\n" +
            //"2)Square numbers");
            //       var choice = Console.ReadLine();
            //       switch (choice)
            //       {
            //           case "1":
            //               transformAction = DoubleNumber;
            //               break;
            //           case "2":
            //               transformAction = Square;
            //               break;
            //       }
        }

        public int DoubleNumber(int x)
        {
            return x * 2;
        }

        public int Square(int x)
        {
            return x * x;
        }

    }
}
