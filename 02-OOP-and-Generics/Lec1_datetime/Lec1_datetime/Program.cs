using System.Globalization;
using System.Threading;
namespace Lec1_datetime
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declare datetime
            //DateTime d1 = new DateTime(2026, 9, 1, 12, 15, 23);
            //Console.WriteLine($"the date of freedom is {d1}");

            //DateTime d2 = new DateTime();
            //Console.WriteLine(d2);//output is the birthday of the gusis

            //DateTime d3 = DateTime.Now;
            //Console.WriteLine(d3);

            //Console.Write("date with a validation: ");
            //DateTime dt1;
            //bool isValid = DateTime.TryParse("10/01/2026",out  dt1);
            //Console.WriteLine(dt1);

            //Console.WriteLine(DateTime.MinValue);
            //Console.WriteLine(DateTime.MaxValue);
            //Console.WriteLine(DateTime.Now.Ticks);
            //Console.WriteLine("---------------------------");
            //PrintDateFromUser();
            //FormatingString();

            //CultureAndCalender();

            //StoreDateAsTicks();
            Project();
        }
        static void PrintDateFromUser()
        {
            Console.WriteLine("Please, Enter the Year");
            int year = 0,month=0,day=0;
            bool isYearValid = int.TryParse(Console.ReadLine(),out year);
            Console.WriteLine("Please, Enter the Month");
            bool isMonthValid = int.TryParse(Console.ReadLine(), out month);
            Console.WriteLine("Please, Enter the Day");
            bool isDayValid = int.TryParse(Console.ReadLine(), out day);

            DateTime dt1= new DateTime(year,month,day);
            Console.WriteLine(dt1);
            DealingWithStrings();
            Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-EG");
            Console.WriteLine();
        }

        static void DealingWithStrings()
        {
            Console.Write("date with a validation: ");
            DateTime dt1;
            //bool isValid = DateTime.TryParse("20/08/2026", out dt1);
            bool isConverted = DateTime.TryParseExact("20/08/2026", "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out dt1);
            Console.WriteLine(dt1.ToString(CultureInfo.InvariantCulture));

        }

        static void FormatingString()
        {
            DateTime dt = DateTime.Now;
            Console.WriteLine(dt.ToString("dd"));
            Console.WriteLine(dt.ToString("MMMM"));
            Console.WriteLine(dt.ToString("dd-MMMM-yyyy hh:mm:ss tt"));
            Console.WriteLine(dt.ToString("hh:mm:ss tt"));
            Console.WriteLine(dt.ToString("f"));
            Console.WriteLine();

        }

        static void CultureAndCalender()
        {
            //change current culture
            Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-EG");
            //Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("ar-EG");

            Calendar mycalender = new HijriCalendar();
            DateTime dt = new DateTime(1447, 10, 6,mycalender);
            
            Console.WriteLine(mycalender.GetDayOfYear(dt)); //output: 1447
            
            Console.WriteLine(dt.ToString("D")); //output: 2026
        }

        //static void StoreDateAsTicks()
        //{
        //    DateTime mydate = DateTime.Now.ToUniversalTime();
        //    Console.WriteLine(mydate.Ticks);

        //    DateTime localDate= mydate.ToLocalTime();
        //    Console.WriteLine(localDate.ToString());
        //}

        static void StoreDateAsTicks()
        {
            DateTime mydate = DateTime.Now.ToUniversalTime();
            long date = mydate.ToUniversalTime().Ticks;
            Console.WriteLine(date.ToString());

            DateTime localDate = new DateTime(date).ToLocalTime();
            localDate.AddMonths(1);
            Console.WriteLine(localDate.ToString());
        }

        static void Project()
        {
            Console.WriteLine("Please enter the date 1 dd/MM/yyyy");
            DateTime dt1;
            bool isValid = DateTime.TryParseExact(Console.ReadLine(), "dd/MMMM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out dt1);
            if (!isValid)
            {
                Console.WriteLine("Please enter a valid date");
                return;
            }
            

            Console.WriteLine("Please enter the date 2 dd/MM/yyyy");
            DateTime dt2;
            bool isValid2 = DateTime.TryParseExact(Console.ReadLine(), "dd/MMMM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out dt2);
            if (!isValid2)
            {
                Console.WriteLine("Please enter a valid date");
                return;
            }

            if (dt1.Ticks > dt2.Ticks)
            {
                TimeSpan newDate = dt1 - dt2;
                Console.WriteLine(newDate.ToString("dd/MMMM/yyyy"));
            }
            else
            {
                dt1.AddTicks(dt2.Ticks);
                Console.WriteLine(dt1.AddTicks(dt2.Ticks).ToString("dd/MMMM/yyyy"));

            }
        }
    }
}
