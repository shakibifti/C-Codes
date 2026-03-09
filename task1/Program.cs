class Program
{


    static void Main(string[] args)
    {
        int[] YOYO = {120,90,150,110,130};

        
        int minimum = YOYO[0];
        int maximum = YOYO[0];

        int total = 0;

        for (int i = 0; i < YOYO.Length; i++)
        {
            total += YOYO[i];
            if (YOYO[i] < minimum)
            {
                minimum = YOYO[i];
            }
            if (YOYO[i] > maximum)
            {
                maximum = YOYO[i];
            }
           

            Console.WriteLine("sales["+ i +"] = "+ YOYO[i]);
        }

  
        Console.WriteLine($"Average Sales: {total / YOYO.Length}");
        Console.WriteLine($"Minimum Sales: {minimum}");
        Console.WriteLine($"Maximum Sales: {maximum}");


    }
}