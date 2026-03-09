class program
{

    public static void Main (string[] args)
    {
        int[,] yo = { { 1, 2, 3, 4 }, { 5, 6, 7, 8 } };

        int rows = yo.GetLength(0);
        int cols = yo.GetLength(1);

        Console.WriteLine("Matrix: ");

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write(yo[i,j] + " ");
            }
            Console.WriteLine();
        }

        //sum
        int total = 0;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                total += yo[i,j];
            }
        }
        Console.WriteLine($"Total sum: {total}");

        Console.ReadKey();
    }
}