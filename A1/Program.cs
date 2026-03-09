// See https://aka.ms/new-console-template for more information
class Program
{
       static void Main(string[] args)
    {


        string  a = "Hello Naziya!!";
        int n = 0;

        Console.WriteLine("Enter how many times you want to print?");
        Console.Write("Enter the number:");

        n = int.Parse(Console.ReadLine());


        for (int i = 1;i<=n;i++)
        {
            Console.WriteLine(i+". "+a);
        }



        
        Console.ReadKey();
    }
}
