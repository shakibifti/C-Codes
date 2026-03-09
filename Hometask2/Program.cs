using System;
class Ticket
{
    public virtual int Price()
    {
        return 0;
    }
}
class CityTicket : Ticket
{
    public override int Price()
    {
        return 30;
    }
}
class IntercityTicket : Ticket
{
    public override int Price()
    {
        return 50;
    }
}
class Program
{
    static void Main()
    {
        Ticket[] tickets = { new CityTicket(), new IntercityTicket(), new CityTicket() };
        int? discount = null;

        Console.WriteLine("No discount:");
        
        
        int total = 0;
        for (int i = 0; i<tickets.Length; i++)
        {
            int price = tickets[i].Price() - discount.GetValueOrDefault(0);
            Console.WriteLine("Item " + i + " => " + price);
            total = total + price;
        }

        Console.WriteLine("Grand = " + total);
        discount = 5;
        Console.WriteLine("\nWith discount = " + discount + ":");
        
        
        total = 0;
        for (int i = 0; i< tickets.Length; i++)
        {
            int price = tickets[i].Price()-discount.GetValueOrDefault(0);
            Console.WriteLine("Item " + i + " => " + price);
            total = total + price;
        
        }


        Console.WriteLine("Grand = " + total);
        Console.ReadKey();
    }
}