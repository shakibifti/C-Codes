class program
{
    static void Main()
    {
        // jagged array

        int[][] scores = new int[][]
        {
            new int[] {1,2},
            new int[] {5,6,7},
            new int[] {9}
        };

        Console.WriteLine("Jagged Array(Total rows): ");

        for (int i = 0; i < scores.Length; i++)
        {
            int rowtotal = 0;

            Console.Write("Row " + i + ": ");

            for (int j = 0; j < scores[i].Length; j++)
            {
                Console.Write(scores[i][j] + " ");
                rowtotal += scores[i][j];
            }
            Console.WriteLine(" >> Total = " + rowtotal);

        }

        Console.ReadKey();
    }
}