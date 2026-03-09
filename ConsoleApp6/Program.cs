using System;

namespace A4_Jagged_Array
{
    class Program
    {
        static void Main(string[] args)
        {
            // Each inner array (row)
            int[][] scores = new int[][]
            {
                new int[] { 5, 7 },       // row 0 has 2 items
                new int[] { 10, 3, 2 },   // row 1 has 3 items
                new int[] { 9 }           // row 2 has 1 item
            };

            Console.WriteLine("Jagged array (row totals):");
            for (int r = 0; r < scores.Length; r++)
            {
                int rowTotal = 0;

                Console.Write("Row " + r + ": ");
                for (int c = 0; c < scores[r].Length; c++)
                {
                    Console.Write(scores[r][c] + " ");
                    rowTotal = rowTotal + scores[r][c];
                }

                Console.WriteLine("Total = " + rowTotal);
            }

            Console.ReadKey();
        }
    }
}