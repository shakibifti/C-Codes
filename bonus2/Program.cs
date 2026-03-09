using System;

public class Employee
{
    public string Name { get; }   // public read-only property
    protected decimal salary;     // protected field

    public Employee(string name, decimal initialSalary)
    {
        Name = name;
        salary = initialSalary;
        Console.WriteLine($"Employee constructed: {Name}");
    }

    public void Show()
    {
        Console.WriteLine($"Name = {Name}, Salary = {salary:F2}");
    }  
} 

public class Manager : Employee
{
    public Manager(string name, decimal initialSalary)
        : base(name, initialSalary)   // call base constructor
    {
        Console.WriteLine($"Manager constructed: {Name}");
    }

    public void GiveRaise(decimal amount)
    {
        if (amount > 0)
        {
            salary += amount;
        }
    }
}

public class Program
{
     static void Main(String [] args)
    {
        Manager m = new Manager("Tony Stark", 25000.00m);
        m.GiveRaise(1500.00m);
        m.Show();
    }
}