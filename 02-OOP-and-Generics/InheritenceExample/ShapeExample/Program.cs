namespace ShapeExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            IShape s1 = new Squar(24);
            IShape s2 = new Triangle(5, 6, 8);
            IShape s3 = new Circle(14);
            IShape s4 = new Rectangle(12, 6);

            List<IShape> list = new List<IShape>();
            list.Add(s1);
            list.Add(s2);
            list.Add(s3);
            list.Add(s4);

            Calculate(list);

        }
        static void Calculate(List<IShape> lstCal)
        {
            foreach (Shape s in lstCal)
            {
                s.Area();
            }
            Console.WriteLine("********************************");

            foreach (var item in lstCal)
            {
                item.Permeiter();
            }
        }
    }
}
