class Employee
{
    public virtual int Bonus()
    {
        return 0;
    }
}
class FullTimeEmployee : Employee
{
    public override int Bonus()
    {

        return 1000;
    }
}
class Manager : Employee
{
    public override int Bonus()
    {
        return  1500;
    }
}
class Program
{
    static void Main()
    {
        Employee E1 = new Employee();
        FullTimeEmployee E2 = new FullTimeEmployee();
        Manager M = new Manager();

        Console.WriteLine("Employee | " + E1.Bonus());
        Console.WriteLine("FullTimeEmployee | " + E2.Bonus());
        Console.WriteLine("Manager | " + M.Bonus());

        int total = E1.Bonus() + E2.Bonus() + M.Bonus();

        Console.WriteLine("Total Bonus = " + total);

        Console.ReadKey();
    }
}