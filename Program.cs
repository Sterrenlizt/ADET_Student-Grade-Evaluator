using System;

namespace StudentGradeEvaluator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("--- Student Grade Evaluation System ---");

                string name;
                while (true)
                {
                    Console.Write("Enter student's full name: ");
                    name = (Console.ReadLine() ?? "").Trim();
                    if (name.Length > 0) break;
                    Console.WriteLine("Name cannot be empty. Please try again.");
                }

                double quiz = ReadGrade("Enter Quiz grade (0-100): ");
                double midterm = ReadGrade("Enter Midterm Examination grade (0-100): ");
                double finalExam = ReadGrade("Enter Final Examination grade (0-100): ");

                double finalGrade = (quiz * 0.30) + (midterm * 0.30) + (finalExam * 0.40);

                string standing;
                if (finalGrade >= 90)
                    standing = "Excellent";
                else if (finalGrade >= 85)
                    standing = "Very Good";
                else if (finalGrade >= 80)
                    standing = "Good";
                else if (finalGrade >= 75)
                    standing = "Satisfactory";
                else
                    standing = "Failed";

                string status = finalGrade >= 75 ? "PASSED" : "FAILED";

                Console.WriteLine();
                Console.WriteLine($"Student: {name}");
                Console.WriteLine($"Final Grade: {finalGrade:F2}");
                Console.WriteLine($"Academic Standing: {standing}");
                Console.WriteLine($"Status: {status}");
                Console.WriteLine();

                Console.Write("Evaluate another student? (y/n): ");
                string again = (Console.ReadLine() ?? "").Trim().ToLower();
                if (again != "y" && again != "yes")
                    break;

                Console.WriteLine();
            }
        }

        static double ReadGrade(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (double.TryParse(input, out double grade) && grade >= 0 && grade <= 100)
                    return grade;

                Console.WriteLine("Invalid grade. Enter a number from 0 to 100.");
            }
        }
    }
}