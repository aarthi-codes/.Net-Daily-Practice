using System;
using System.Collections.Generic;
using System.Linq;

class GroupBy
{
    public static void Run()
    {
        List<string> departments = new List<string>
        {
            "IT", "CSE", "IT", "ECE", "CSE", "IT"
        };

        var result = departments.GroupBy(d => d);

        foreach (var group in result)
        {
            Console.WriteLine("Department: " + group.Key);
            Console.WriteLine("Count: " + group.Count());
        }
    }
}