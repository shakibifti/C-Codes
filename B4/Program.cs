using System;

class Member
{
    public string Name;
    public int Id;
    public static string Prefix;

    static Member()
    {
        Prefix = "MEM";
        Console.WriteLine("Static ctor ran.");
    }

    public Member()
    {

        Name = "Unknown";
        Id = 0;
    }

    public Member(string name, int id)
    {
        Name = name;
       Id = id;
    }

    public Member(Member other)
    {
        Name = other.Name;
        Id = other.Id;
    }

    public void Show()
    {
        Console.WriteLine($"{Prefix}-{Id}: {Name}");
    }
}

class Program
{
    static void Main()
    {
        Member m1 = new Member();
        m1.Show();

        Member m2 = new Member("Shakib", 101);
        m2.Show();

        Member m3 = new Member(m2);
        m3.Show();

        Console.WriteLine("\nTiny loop:");
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine(i);
        }

        Console.ReadKey();
    }
}