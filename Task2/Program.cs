
class program
{
    static void Main(string[] args)
    {
        Console.WriteLine("How many numbers?");
        string sizeText = Console.ReadLine();
        int n = int.Parse(sizeText);

        int[] num = new int[n];

        int sum = 0;

        
        for (int i = 0; i < n; i++)
        {
            Console.Write("Enter number [" + i + "]= ");
            string numText = Console.ReadLine();
            num[i] = int.Parse(numText);
        }


        Console.WriteLine("You entered: ");


        foreach (int number in num)
        {

            Console.WriteLine(number + " ");
            sum += number;
        }

        Console.WriteLine("Sum: " + sum);

        Console.ReadKey();

    }
}