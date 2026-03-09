

class Member
{
    protected string Name;
    protected int points;

    public Member(string name)
    {
        Name = name;
        points = 0;
    }

    public void Show()
    {
        Console.WriteLine($"{Name} | Points = {points}");
    }
}

class StudentMember : Member
{
    public StudentMember(string name) : base(name) 
    {  }

    public void Borrow()
    {
        points += 1;
    }
}

class TeacherMember : Member
{
    public TeacherMember(string name) : base(name) 
    {  }

    public void Borrow()
    {
        points += 2;
    }
}

class Program
{
    static void Main(string[] args)
    {
        StudentMember  S1 = new StudentMember("Nila");
        TeacherMember T1 = new TeacherMember("Rafi");

        
        S1.Borrow();
        S1.Borrow();


        T1.Borrow();

        T1.Borrow();

        S1.Show();
        T1.Show();

        Console.ReadKey();

        
    }
}
    