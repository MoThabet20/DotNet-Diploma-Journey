namespace InheritenceExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Pet oPet = new Pet();

            Animal oAnimal = new Animal();
            
            Dog oDog = new Dog();
            oDog.EyeColor = "red";

            Cat oCat = new Cat();
            oCat.SoundType = "Meooo";

            Turtel oTurtel = new Turtel();
            oTurtel.Name = "Seva";

            Animal oAnimal2 = new Dog();
            Animal oAnimal3 = new Cat();


            List<Animal> lstAnimals = new List<Animal>();
            lstAnimals.Add(oAnimal2);
            lstAnimals.Add(oAnimal3);
            lstAnimals.Add(oAnimal);
            lstAnimals.Add(new Animal());
            lstAnimals.Add(new Dog());
            lstAnimals.Add(new Cat());
            CheckAnimals(lstAnimals);
        }

       public static void CheckAnimals(List<Animal>list)
        {
            foreach (var item in list)
            {
                if(item is Cat)
                {
                    Console.WriteLine("it is a cat...");
                    Cat cat = (Cat)item;
                }
                else if (item is Dog)
                {
                    Console.WriteLine("it is a Dog...");
                    Dog dog = (Dog)item;
                }
                else if (item is Animal)
                {
                    Console.WriteLine("it is a abstract Animal...");
                }

            }
        }

    }
}



