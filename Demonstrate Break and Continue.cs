using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Using break:");

        for (int i = 1; i <= 10; i++)
        {
            if (i == 5)
            {
                break;  // stops loop
            }
            Console.WriteLine(i);
        }

        Console.WriteLine("\nUsing continue:");

        for (int i = 1; i <= 10; i++)
        {
            if (i == 5)
            {
                continue;  // skip 5
            }
            Console.WriteLine(i);
        }
    }
}