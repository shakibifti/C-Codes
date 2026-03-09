// See https://aka.ms/new-console-template for more information
using System;

public static class Helpers
{
    public static int SumAll(params int[] numbers)
    {
        int sum = 0;
        if (numbers == null)
        {
            return 0;
        }
        foreach (int n in numbers)
        {
            sum += n;
        }
        return sum;
    }

    public static void AddBonus(ref int total, int bonus)
    {
        total += bonus;
    }
}

class Program
{
    static void Main(string[] args)
    {
        int[][] students = new int[][]
        {
            new int[] { 50, 60 }, // Student 0
            new int[] { 70, 75 }, // Student 1
            new int[] { 80 }      // Student 2
        };

        for (int i = 0; i < students.Length; i++)
        {
            int total = Helpers.SumAll(students[i]);
            Console.WriteLine($"Student {i}: {string.Join(" ", students[i])} | Total = {total}");
        }

        int total2 = Helpers.SumAll(students[2]);
        Helpers.AddBonus(ref total2, 5);
        Console.WriteLine($"Student 2 (after bonus) Total = {total2}");
        Console.ReadKey();
    }
}