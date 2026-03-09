

class Person
{


    public string Name { get; private set; }
    public Person(string name)
    {
        Name = name;
    }

    public void show()
    {
        Console.WriteLine("Person Name: " + Name);
    }
}


 class  Student : Person
{
    
    public String StudentId { get; private set; }
    public Student(string name, string Id) : base(name)
    {
        StudentId = Id;
    }


    public void showStudent()
    {
        show();
        Console.WriteLine("Student ID: " + StudentId);
    }


}


class Program
{
    static void Main()
    {
        Person p = new Person("Iftikher");
        p.show();

        Student s = new Student("Shakib", "57979");
        s.showStudent();

        Console.ReadKey();


    }
}