using System.Collections;

namespace CustomGenericList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            ItLegenedList<string> strList= new ItLegenedList<string>();
            //ItLegenedList<string> list= new ItLegenedList<string>(10);

            strList.Add("Ali Shahin");
            strList.Add("Mohamed Thabet");
            strList.Add("Khaleel");
            strList.Add("Mahmoud Sayed");
            strList.Add("Medhat");
            strList.Add("Hussien");
            strList.Sort();
            //strList.Reverse();
            //strList.RemoveAll();
            //strList.Clear();
            //strList.InsertRange(3, new string[] {"Oun","Abdallah","Ahmed","Amr"});
            //strList.Insert(4, "HSayed");
            //strList.RemoveRange(4, 4);
            //strList.AddRange(new string[] { "Rana", "Soha", "Menna", "Maram" });
            
            strList[0] = "Ali Shahin";
            strList[1] = "Mohamed Thabet";
            strList[2] = "Khaleel";

            ItLegenedList<Person> lstPerson = new ItLegenedList<Person>();
            lstPerson.Add(new Person() { Id = 1 });
            lstPerson.Add(new Person() { Id = 2 });
            lstPerson.Add(new Person() { Id = 3 });
            lstPerson.Add(new Person() { Id = 4 });

            var person = new Person() { Id = 5 };
            lstPerson.Sort();

        }
    }
}
