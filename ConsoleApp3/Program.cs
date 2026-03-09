// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Mode (Info/Status/Exit: ");

        string mode = Console.ReadLine();

        if (mode == "Info")
        {
            Console.WriteLine("I am info");
        }

        else if (mode == "Status")
        {
            Console.WriteLine("i am status");
        }
        else if (mode == "Exit")
        {
            Console.WriteLine("Exit");
        }
        else
        {
            Console.WriteLine("Unknown");
        }

        Console.ReadKey();
    }
}
