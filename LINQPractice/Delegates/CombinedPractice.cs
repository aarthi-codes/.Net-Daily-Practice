using System;

class CombinedPractice
{
    public static void Run()
    {
        int marks = 35;

        Action<int> printMarks = score =>
            Console.WriteLine($"Marks: {score}");

        Func<int, int> calculateBonusMarks = score => score + 5;

        Predicate<int> hasPassed = score => score >= 40;

        int bonusMarks = calculateBonusMarks(marks);

        printMarks(marks);
        printMarks(bonusMarks);

        Console.WriteLine($"Passed: {hasPassed(bonusMarks)}");
    }
}