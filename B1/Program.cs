
    class Note
    {
        public string Content { get; set; }
    }
    class Program
    {
        class Build
        {
            public const string Product = "LabSuite";
            public readonly string Channel;
            public Build()
            {
                Channel = "Stable";
            }
        }
        static void Main()
        {
            int rooms = 12;
            double rate = 0.75;
            bool open = true;
            char grade = 'A';

            Console.WriteLine("Task1 :");
            Console.WriteLine($"Rooms: {rooms}, Rate: {rate}, Open: {open}, Grade: {grade}");
            Console.WriteLine("\nTask2 :");

            int a = 5;
            int b = a;
            a = 10;

            Console.WriteLine($"a: {a}, b: {b}");
            Note note1 = new Note { Content = "Original Note" };
            Note note2 = note1;

            note1.Content = "Update Note: ";

            Console.WriteLine($"note1: {note1.Content}, note2: {note2.Content}");
            Console.WriteLine("\nTask 3:");


            Build build = new Build();
            Console.WriteLine($"Product: {Build.Product}, Channel: {build.Channel}");
        }
    }
