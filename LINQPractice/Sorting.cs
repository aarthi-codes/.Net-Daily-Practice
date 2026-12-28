using System;
using System.Collections.Generic;
using System.Linq;

class Sorting
{
    public static void Run()
    {
        List<int> marks = new List<int> { 80, 45, 90, 60, 75 };

        var ascending = marks.OrderBy(m => m);

        Console.WriteLine("Ascending:");

        foreach (int mark in ascending)
        {
            Console.WriteLine(mark);
        }

        var descending = marks.OrderByDescending(m => m);

        Console.WriteLine("Descending:");

        foreach (int mark in descending)
        {
            Console.WriteLine(mark);
        }
    }
}