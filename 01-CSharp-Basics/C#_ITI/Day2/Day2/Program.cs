namespace Day2
{
    [Flags] //Enum
    enum Weather
    {
        sunny =1,
        windy=2,
        Normaly=4,
        cloudy=8,
    }

    internal class Program
    {
        /*static void Test(int a)
        {
            a = 10;
        }
        static void Test(person obj) 
        {
            //obj = new person();
            obj.id = 15;
        }*/
        static void Main(string[] args)
        {
            #region Ref type
            /*person p; //reference (person) indicates on an object in heap
            person pp = new person(); //create an object in the heap and
                                      //pp contains on an address of this object
            //Note : value type : can not be null
            //Note : reference type : can be null(for the compiler)
            //but error in runtime
            
            int x = 3;
            person p1 = new person();
            p1.id = 6;
            person p2 = new person();
            p2 = p1;
            Test(x);
            Test(p1);
            Test(p2);
            Console.WriteLine(p1.id);
            Console.WriteLine(p2.id);
            Console.WriteLine(x);
            //cant not send obj from function to another
            //but send only reference
            */
            #endregion
            person p = new person();
            p.id = 1;
            p.Type=Gender.Male;
            Gender g2 = (Gender)1;//explicit casting 
            /*
             //if (p.Type == Gender.Male)
             //    Console.WriteLine("Male");
             //else
             //    Console.WriteLine("Female");
             //Console.WriteLine(g2);
            */
            
            #region Enum
            /*Weather weatherState = Weather.sunny | Weather.Normaly;
            Console.WriteLine(weatherState);
            */
            #endregion

            Complex c1;
            Complex c2 = new Complex();
            Complex c3 = new Complex (3,5);
            Complex c4 = new Complex(6, 7);
            Complex c5 = c3 + c4;
            Console.WriteLine(c5);
        }
    }
}
