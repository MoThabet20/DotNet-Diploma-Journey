namespace BasicNonification
{
    internal class Program
    {
        //delegate intialization
       // public delegate void Notifiy(string tittle, string body);
        
        static void Main(string[] args)
        {
           Action<string,string> Notifiy;
            Notifiy = SendEmail;
            Notifiy("", "");

            Action<string, string> smsNotifiy;
            smsNotifiy = SendSMS;
            smsNotifiy("", "");

            Action<string, string> mixNotifiy;
            smsNotifiy += SendEmail;//+ method
            smsNotifiy("", "");
            //smsNotifiy += emailNotifiy; // + full delegate
            mixNotifiy =SendEmail ;
            mixNotifiy += smsNotifiy;
            mixNotifiy("", "");
            mixNotifiy -= SendEmail;
            mixNotifiy("", "");

        }

        static void SendEmail(string title, string body)
        {
            Console.WriteLine("Email has been sent");
        }
        static void SendSMS(string title, string body)
        {
            Console.WriteLine("SMS has been sent");
        }
    }
}
