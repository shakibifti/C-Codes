using System;


public delegate void Msg(string m);

class Program
{
   
    public static void ShowA(string m)
    {
        Console.WriteLine("A: " + m);
    }

    public static void ShowB(string m)
    {
        Console.WriteLine("B: " + m);
    }

    static void Main()
    {
        
        Msg d = ShowA;
        d += ShowB;
        d("Hello");
        d -= ShowA;
        d("Hello");

        Msg anon = delegate (string x)
        {
            Console.WriteLine("Anon: " + x);
        };

        anon("Test");

        dynamic t = "World";
        Console.WriteLine(t.ToUpper());



        Console.ReadKey();



    }
}
