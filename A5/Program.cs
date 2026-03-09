class YOO
{
    public string Titel;
    public string DataText;

    public void  show()
    {
        Console.WriteLine($"Titel: {Titel}, DataText: {DataText}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        YOO  a = new YOO();
        a.Titel = "MySElf";
        a.DataText = "Md Shakib Iftikher ";
        a.show();


    }
}