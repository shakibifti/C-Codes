// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        int ticket = 4;
        int ticketPrice = 120;

        int subtotal = ticket * ticketPrice;
        int discount = 30;
        int total = subtotal - discount;

        Console.WriteLine($"Subtotal: {subtotal}");
        Console.WriteLine($"Discount: {discount}");
        Console.WriteLine($"Total: {total}");
        Console.WriteLine($"Subtotal: {subtotal}");
        Console.ReadKey();
    }
}