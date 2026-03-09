class program
{
    static void Main()
    {
        // jagged array

        int[][]student = new int[][]
        {
            new int[] {50,60},
            new int[] {70,75},
            new int[] {80}
        };

        Console.WriteLine("Jagged Array(Total rows): ");

        for (int i = 0; i <student.Length; i++)
        {
            int rowtotal = 0;
            int bouns = 0;

            Console.Write("Student " + i + ": ");

            for (int j = 0; j <student[i].Length; j++)
            {
                Console.Write(student[i][j] + " ");
                rowtotal +=student[i][j];

                if (rowtotal == 80)
                {
                   bouns = rowtotal + 5;
                }

            }
            Console.WriteLine(" | Total = " + rowtotal);
            Console.WriteLine("Student " + i + ": bouns = " + bouns);


        }

        Console.ReadKey();
    }
}