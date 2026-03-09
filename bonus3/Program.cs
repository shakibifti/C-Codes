using System;


    // 1. Base class Notification
    class Notification
    {
        public virtual string Message()
        {
            return "Generic notification";
        }

        public void Send()
        {
            Console.WriteLine(Message());
        }
    }

    // 2. Derived class EmailNotification
    class EmailNotification : Notification
    {
        private string email;

        public EmailNotification(string email)
        {
            this.email = email;
        }

        public override string Message()
        {
            return $"Email sent to {email}";
        }
    }

    // 3. Derived class SmsNotification
    class SmsNotification : Notification
    {
        private string number;

        public SmsNotification(string number)
        {
            this.number = number;
        }

        public override string Message()
        {
            return $"SMS sent to {number}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 4. Construct Notification[] array
            Notification[] notifications = new Notification[]
            {
                new EmailNotification("strange@marvels.com"),
                new SmsNotification("+8801711000000"),
                new SmsNotification("+8801711000001")
            };

            // Loop through and call Send()
            foreach (Notification n in notifications)
            {
                n.Send();
            }
        Console.ReadKey();
        }
    }
 