namespace BasicNotificationOOP
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Hello");
            INotification notification = new EmailNotification();
            Action<string, string> Notifiy;

            Notifiy = notification.Send;
            notification = new SMSNotification();
            Notifiy += notification.Send;

            Order od = new Order(Notifiy);
            od.Create();

        }
    }

}
