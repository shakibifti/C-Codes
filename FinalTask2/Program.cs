using System;

class SimpleCollection
{


    private int[] items = new int[10];
    private string[] keys = new string[10];
    private int[] values = new int[10];

    private int count = 0;

    
    public int this[int index]
    {
        get { return items[index]; }
        set { items[index] = value; }

    }

   
    public int this[string key]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (keys[i] == key)
                {
                    return values[i];
                }
            }
            return 0;
        }
        set
        {
            for (int i = 0; i < count; i++)
            {
                if (keys[i] == key)
                {
                    values[i] = value;
                    return;
                }
            }
            keys[count] = key;
            values[count] = value;
            count++;
        }
    }
}

class Matrix
{
    private int[,] data = new int[2, 2];

    public int this[int row, int col]
    {

        get { return data[row, col]; }
        set { data[row, col] = value; }
    }
}


class ExprCollection
{
    private int[] arr = new int[5];

    public int this[int index]
    {
        get => arr[index];
        set => arr[index] = value;
    }
}

class Program
{
    static void Main()
    {
        SimpleCollection sc = new SimpleCollection();
        sc[0] = 50;
        sc["score"] = 95;

        Console.WriteLine("sc[0] = " + sc[0]);
        Console.WriteLine("sc[\"score\"] = " + sc["score"]);

        Matrix m = new Matrix();
        m[0, 1] = 10;
        Console.WriteLine("m[0,1] = " + m[0, 1]);

        ExprCollection ex = new ExprCollection();
        ex[2] = 42;
        Console.WriteLine("ex[2] = " + ex[2]);

        Console.ReadKey();
    }
}
