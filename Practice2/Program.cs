//class Person
//{
//    public string Name 
//    { 
//        get; 
//        private set; 
//    }
//    public Person(string name) 
//    { 
//        Name = name; 
//    }
//    public void ShowName()
//    {
//        Console.WriteLine("Person: " + Name);
//    }
//}


class Person
{
    protected string Name; // Changed from private to protected

    public Person(string name) // parameterized constructor
    {
        Name = name;
    }

    public void Setname(string name)
    {
        Name = name;
    }

    public string getname()
    {
        return Name;
    }

    public void ShowName()
    {
        Console.WriteLine("Person: " + Name);
    }
}



class Student : Person
{
    public string StudentId 
    { 
        get; private set; 
    }
    public Student(string name, string id) : base(name) 
    {
        StudentId = id; 
    }
    public void ShowStudent()
    {
        Console.WriteLine("Student: " + StudentId + " (" + Name + ")");
    }
}
class Teacher : Person
{
    public string Department { get; private set; }
    public Teacher(string name, string dept) : base(name) { Department = dept; }
    public void ShowTeacher()
    {
        Console.WriteLine("Teacher: " + Name + " [" + Department + "]");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Student s = new Student("Bose", "S-001");
        Teacher t = new Teacher("Arnob", "CSE");

        s.ShowName();    // from base
        s.ShowStudent(); // child 1

        t.ShowName();    // from base
        t.ShowTeacher(); // child 2

        Console.ReadKey();
    }
}