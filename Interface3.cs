using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M1Practicee

{
    public interface INotification
    {
        public void SendNotification(string message);
    }

    public class EmailNotification : INotification
    {
        public void SendNotification(string message)
        {
            Console.WriteLine("Email Sent : " + message);
        }
    }

    public class SMSNotification : INotification
    {
        public void SendNotification(string message)
        {
            Console.WriteLine("SMS Sent : " + message);
        }
    }
    public class PushNotification : INotification
    {

        public void SendNotification(string message)
        {
            Console.WriteLine("Push Notification : " + message);
        }
    }
    public class Interface3
    {

        public static void Main(string[] args)
        {
            INotification notification;
            Console.WriteLine("Enter message");
            string message = Console.ReadLine();

            Console.WriteLine("Select Notification Type:");
            string type = Console.ReadLine();

            if (type == "Email")
            {

                notification = new EmailNotification();
                notification.SendNotification(message);

            }
            else if (type == "SMS")
            {
                notification = new SMSNotification();
                notification.SendNotification(message);
            }

            else if (type == "Push")
            {
                notification = new PushNotification();
                notification.SendNotification(message);
            }
            else
            {
                Console.WriteLine("Invalid type");
            }
        }
    }
}
