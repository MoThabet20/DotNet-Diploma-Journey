namespace HotelReservationProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Wrapper w = new Wrapper();
            w.Container.Show(); ;
        }
    }
    class Planet { public void Orbit() { Console.Write("Wide"); } }
    class Earth : Planet { public new void Orbit() { Console.Write("Tight"); } }
}
public class Container
{
    private string name = "Inner";
    public void Show() { Console.WriteLine(name); }
}

public class Wrapper
{
    public Container Container { get; set; } = new Container();
}
