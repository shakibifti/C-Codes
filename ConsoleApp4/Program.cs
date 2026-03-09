// See https://aka.ms/new-console-template for more information
class artical
{
    public string Title;
    public string Author;

    public void show()
    {
        Console.WriteLine($"Title: {Title}, Author: {Author}");
    }
}

class Program
{
    
    static void Main(string[] args)
    {
       artical a = new artical();
        a.Title = "MySelf";
        a.Author = "Shakib";
        a.show();
    }
}
