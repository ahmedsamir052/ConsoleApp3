using System;

namespace AssignmentSolution
{
    // Part 1 : Enum
    // -----------------------
    enum DayOfWeek
    {
        Saturday = 1,
        Sunday,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday
    }

    class Program
    {
        static void Main(string[] args)
        {
            RunPasswordValidationTask();
            Console.WriteLine("\n---------------------------\n");
            RunEnumTask();
            Console.WriteLine("\n---------------------------\n");
            RunArrayStatisticsTask();
            Console.WriteLine("\n---------------------------\n");
            RunStudentGradesMatrixTask();
        }

        // Question 05 : Password Validation
        // ------------------------------------
        static void RunPasswordValidationTask()
        {
            int attempts = 0;
            const int maxAttempts = 5;
            bool isValidPassword = false;

            do
            {
                Console.Write("Enter your password: ");
                string password = Console.ReadLine();

                attempts++;

                bool hasMinLength = password.Length >= 8;
                bool hasUpperCase = false;
                bool hasDigit = false;
                bool hasNoSpaces = !password.Contains(" ");
                foreach (char c in password)
                {
                    if (char.IsUpper(c))
                        hasUpperCase = true;

                    if (char.IsDigit(c))
                        hasDigit = true;
                }

                if (hasMinLength && hasUpperCase && hasDigit && hasNoSpaces)
                {
                    isValidPassword = true;
                    Console.WriteLine("Password accepted!");
                }
                else
                {
                    Console.WriteLine("Invalid password. You violated:");

                    if (!hasMinLength)
                        Console.WriteLine("- Must be at least 8 characters");

                    if (!hasUpperCase)
                        Console.WriteLine("- Must contain at least one uppercase letter");

                    if (!hasDigit)
                        Console.WriteLine("- Must contain at least one digit");

                    if (!hasNoSpaces)
                        Console.WriteLine("- Must not contain spaces");

                    if (attempts == maxAttempts)
                    {
                        Console.WriteLine("Account locked");
                        return;
                    }

                    Console.WriteLine($"Attempts left: {maxAttempts - attempts}");
                    Console.WriteLine();
                }

            } while (!isValidPassword && attempts < maxAttempts);
        }


        // Part 1 Method
        // ----------------------
        static void RunEnumTask()
        {
            Console.Write("Enter a day number (1-7): ");
            int dayNumber = Convert.ToInt32(Console.ReadLine());

            if (dayNumber < 1 || dayNumber > 7)
            {
                Console.WriteLine("Invalid number. Please enter a number between 1 and 7.");
                return;
            }

            DayOfWeek selectedDay = (DayOfWeek)dayNumber;
            Console.WriteLine($"Day: {selectedDay}");

            switch (selectedDay)
            {
                case DayOfWeek.Saturday:
                case DayOfWeek.Sunday:
                    Console.WriteLine("It's the Weekend");
                    break;
                default:
                    Console.WriteLine("It's a Workday");
                    break;
            }
        }
        
        
        // Part 2 Method Q1
        // ---------------------------
        static void RunArrayStatisticsTask()
        {
            Console.Write("Enter array size: ");
            int size = Convert.ToInt32(Console.ReadLine());

            int[] numbers = new int[size];

            int sum = 0;
            int max;
            int min;

            for (int i = 0; i < size; i++)
            {
                Console.Write($"Enter element [{i}]: ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }

            max = numbers[0];
            min = numbers[0];

            for (int i = 0; i < size; i++)
            {
                sum += numbers[i];

                if (numbers[i] > max)
                    max = numbers[i];

                if (numbers[i] < min)
                    min = numbers[i];
            }

            double average = (double)sum / size;

            Console.WriteLine($"\nSum = {sum}");
            Console.WriteLine($"Average = {average}");
            Console.WriteLine($"Max = {max}");
            Console.WriteLine($"Min = {min}");

            Console.Write("Reverse = ");
            for (int i = size - 1; i >= 0; i--)
            {
                Console.Write(numbers[i]);

                if (i > 0)
                    Console.Write(", ");
            }

            Console.WriteLine();
        }
        
        
        // Part 2 - Q2 : Student Grades Matrix
        // --------------------
        static void RunStudentGradesMatrixTask()
        {
            int studentsCount = 3;
            int subjectsCount = 4;
            int[,] grades = new int[studentsCount, subjectsCount];
            int totalSum = 0;
            for (int i = 0; i < studentsCount; i++)
            {
                Console.WriteLine($"\nEntering grades for Student {i + 1}:");
                for (int j = 0; j < subjectsCount; j++)
                {
                    Console.Write($"Enter grade for subject {j + 1}: ");
                    grades[i, j] = Convert.ToInt32(Console.ReadLine());
                    totalSum += grades[i, j];
                }
            }
            Console.WriteLine("\n--- Student Averages ---");
            for (int i = 0; i < studentsCount; i++)
            {
                int studentSum = 0;
                for (int j = 0; j < subjectsCount; j++)
                {
                    studentSum += grades[i, j];
                }
                double studentAverage = (double)studentSum / subjectsCount;
                Console.WriteLine($"Student {i + 1} Average = {studentAverage}");
            }
            double classAverage = (double)totalSum / (studentsCount * subjectsCount);
            Console.WriteLine($"\nOverall Class Average = {classAverage}");
        }
    }
}