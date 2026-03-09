class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("(INFO/STATUS/EXIT): ");

        string input = Console.ReadLine();

        if (input == "INFO")
        {
            Console.WriteLine("Its info");

        }
        else if (input == "STATUS")
        {
            Console.WriteLine("Its status");
        }
        else if (input == "EXIT")
        {
            Console.WriteLine("Exiting");
        }
        else
        {
            Console.WriteLine("Unknown command");
        }

    }
}