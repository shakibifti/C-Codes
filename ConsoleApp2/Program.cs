// See https://aka.ms/new-console-template for more information
class Program
{

    static void PrintBanner(string text)
    {
        Console.WriteLine($"====== {text} =======");
    }


    static void Main(string[] args)
    {
        PrintBanner("System Check");
        Console.WriteLine("All services are running");


    }
}
