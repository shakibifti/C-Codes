
class NameProcessor
{
    static void Main()
    {
        Console.Write("Enter first name: ");
        string first = Console.ReadLine();

        Console.Write("Enter last name: ");
        string last = Console.ReadLine();

        string fullConcat = first + " " + last;
        Console.WriteLine($"\nFull name (concatenation): {fullConcat}");

      
        string fullInterpolated = $"{first} {last}";
        Console.WriteLine($"Full name (interpolation): {fullInterpolated}");

        char firstInitial = string.IsNullOrEmpty(first) ? '?' : first[0];
        char lastInitial = string.IsNullOrEmpty(last) ? '?' : last[0];

        Console.WriteLine($"Initials: {firstInitial}{lastInitial}");

        Console.ReadKey();
    }
}