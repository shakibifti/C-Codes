// See https://aka.ms/new-console-template for more information
using System.ComponentModel;

class Program
{
    static void Main(string[] args)
    {
        //First code
        Console.WriteLine("Profile name: ");
        string profileName = Console.ReadLine();

        Console.WriteLine("City: ");
        string city = Console.ReadLine();

        Console.WriteLine("Hello " + profileName + ", I am from " + city);

        Console.WriteLine($"welcome {profileName}. You are from {city}");

        Console.ReadKey();




        // Second code

        //int ticket = 3;
        //int ticketPrice = 150;

        //int subtotal = ticket * ticketPrice;
        //int discount = 50;
        //int total = subtotal - discount;

        //Console.WriteLine($"Subtotal: {subtotal}");
        //Console.WriteLine($"Discount: {discount}");
        //Console.WriteLine($"Total: {total}");
        //Console.WriteLine($"Subtotal: {subtotal}");
        //Console.ReadKey();


    }
}
