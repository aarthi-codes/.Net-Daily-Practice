using System;
using System.Collections.Generic;
using System.Linq;

class WhereSelectOrder
{
    public static void Run()
    {
        List<int> marks = new List<int>
        {
            45, 70, 85, 55, 90, 65
        };

        var result = marks
            .Where(m => m > 60)
            .Select(m => m + 5)
            .OrderByDescending(m => m);

        foreach (int mark in result)
        {
            Console.WriteLine(mark);
        }
    }
}