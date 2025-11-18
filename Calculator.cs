using System;
using System.Collections.Generic;
using System.Text;

namespace Week4_Workshop
{
    internal class Calculator
    {
        // Method 1: Prints welcome message
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // Method 2: Add two numbers and return the result
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Method 3: Multiply with optional parameter (default value = 1)
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}
