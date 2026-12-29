using System;
using System.Collections.Generic;
using System.Linq;

namespace _02___Collections.Exercises
{
    internal class Exercise_D7
    {
        /*
            Given `Dictionary<string,int> scores`, use LINQ to print:
            1. the student with the highest score (which operator returns the *key*, not only the max value?),
            2. the average,
            3. a **new dictionary** with only the students above the average,
            4. all students sorted by score descending.
         */

        static void Main(string[] args)
        {
            var scores = new Dictionary<string, int>
            {
                ["Mahmoud"] = 90,
                ["Anas"] = 85,
                ["Great"] = 32,
                ["Jawad"] = 45
            };

            // 1. Assigns the KeyValuePair<string, int> to a variable
            int max = scores.Values.Max();
            KeyValuePair<string, int> top = scores.First(kvp => kvp.Value == max);

            Console.WriteLine($"Top Student [Name: {top.Key}, Mark: {top.Value}]");
            
            // 2. Calculate Average
            var average = scores.Values.Average();
            Console.WriteLine($"Average: {average:F2}");

            // 3. Dictionary with students above average
            Dictionary<string, int> studentsAboveAverage = scores
                                                            .Where(kvp => kvp.Value > average)
                                                            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            Console.WriteLine("Students Above Average:\n");
            foreach (var student in studentsAboveAverage)
                Console.WriteLine($"Name: {student.Key}, Mark: {student.Value}");

            // 4. All students sorted descending
            var sortedStudents = scores
                .OrderBy(kvp => kvp.Value)
                .ThenBy(kvp => kvp.Key, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine($"\nStudents sorted ascending:\n");
            foreach (var student in sortedStudents)
                Console.WriteLine($"Name: {student.Key}, Mark: {student.Value}");
        }
    }
}
