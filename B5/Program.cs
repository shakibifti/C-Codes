
class Ticket
{
    public int Number;
    public string Issue;
    public static int TotalIssued = 0;

    public Ticket(string issue)
    {
        TotalIssued++;
        Number = TotalIssued;
        Issue = issue;
    }

    public void Show()
    {
        Console.WriteLine($"Ticket{Number}: {Issue}");
    }
}

struct Point2D
{
    public int X, Y;

    public Point2D(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Show()
    {
        Console.WriteLine($"Point at ({X},{Y})");
    }
}

class Tag
{
    public string Text;

    public Tag(string text)
    {
        Text = text;
    }

    public void Show()
    {
        Console.WriteLine($"Tag: {Text}");
    }
}

enum Importance
{
    Low,
    Medium,
    High
}

class Program
{
    static void Main()
    {
        Ticket t1 = new Ticket("Wi-Fi not working");
        Ticket t2 = new Ticket("Projector issue");
        t1.Show();
        t2.Show();
        Console.WriteLine($"Total tickets issued: {Ticket.TotalIssued}");

        Point2D p1 = new Point2D(10, 20);
        Point2D p2 = p1; 
        p2.X += 5;   

        Console.WriteLine("\nStruct (Point2D) Value Semantics:");
        p1.Show(); 
        p2.Show(); 

        Tag tag1 = new Tag("Library");
        Tag tag2 = tag1; 
        tag2.Text = "Cafeteria"; 

        Console.WriteLine("\nClass(Tag) Reference Semantics:");
        tag1.Show();
        tag2.Show();

        Importance level = Importance.High;
        Console.WriteLine("\nPin Importance:");
        Console.WriteLine($"Importance: {level}");

        if (level == Importance.High)
        {
            Console.WriteLine("This pin marks a high priority location.");
        }

        Console.ReadKey();
    }
}