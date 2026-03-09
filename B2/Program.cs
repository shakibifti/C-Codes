
class CastingAndDivision
{
    static void Main()
    {
       
        int n = 8;
        double d = n; 
        Console.WriteLine($"Implicit casting int to double: n = {n}, d = {d}");

        double price = 199.9;
        int rounded = (int)price; 
        Console.WriteLine($"Explicit casting double to int: price = {price}, rounded = {rounded}");

        int intResult = 9 / 4;

        Console.WriteLine($"Integer division 9 / 4 = {intResult}");

        
        double floatResult = 9.0/4;

        Console.WriteLine($"Floating-point division 9.0 / 4 = {floatResult}");
    }
}