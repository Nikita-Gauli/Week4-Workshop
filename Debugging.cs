using System;

namespace Week4_Workshop
{
    internal static class Debugging
    {
        public static void RunDebuggingDemo()
        {
            Console.WriteLine("\n--- Debugging Demo ---\n");

            Console.Write("Enter marks (integer): ");
            string? marksInput = Console.ReadLine();
            bool okMarks = int.TryParse(marksInput, out int marks);

            Console.Write("Enter total (integer): ");
            string? totalInput = Console.ReadLine();
            bool okTotal = int.TryParse(totalInput, out int total);

            if (!okMarks || !okTotal)
            {
                Console.WriteLine("Invalid input. Please enter valid integers.");
                return;
            }

            if (total == 0)
            {
                Console.WriteLine("Total must not be zero.");
                return;
            }

            // BREAKPOINT 1: set a breakpoint on the next executable line (before calculation)
            // Intentionally use the expression from the exercise to demonstrate the bug:
            double percentage = marks / total * 100; // <-- BUG: integer division happens here

            // BREAKPOINT 2: set a breakpoint on the next executable line (after calculation)
            Console.WriteLine($"Calculated percentage (buggy): {percentage}");

            // Show the correct calculation so you can compare while debugging:
            double corrected = (double)marks / total * 100;
            Console.WriteLine($"Corrected percentage: {corrected}");

            // Question 3 (commented in program):
            // 3) Why is the output incorrect?
            //    Because 'marks' and 'total' are ints. Dividing two ints performs integer division,
            //    which truncates the fractional part before the result is stored into the double.
            //    So marks/total produces an integer result (e.g., 7/10 => 0) and then *100 gives 0.0.
            //
            //    How to correct:
            //    Cast at least one operand to double (example above), or use a double literal:
            //      double percentageFixed = (double)marks / total * 100;
            //      // or
            //      double percentageFixed = marks * 100.0 / total;
        }
    }
}
