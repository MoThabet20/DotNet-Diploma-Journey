using RestuarantSystem.Classes;

namespace RestuarantSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            User user = new Resturant();
            user.DisplayInfo();
            user = new Admin();
            user.DisplayInfo();
        }
    }
}
