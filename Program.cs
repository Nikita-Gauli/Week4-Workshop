using System;

namespace Week4_Workshop
{
    internal class Student
    {
        public string studentName;
        public int studentAge;
        public string studentAddress; 

        public static string collegeName = "IIC College";
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // ---------------- STUDENT SECTION ----------------
            Student s1 = new Student();
            s1.studentName = "Naina Shigh Gauli";
            s1.studentAge = 20;
            s1.studentAddress = "Kathmandu";

            Student s2 = new Student();
            s2.studentName = "Nikita Gauli";
            s2.studentAge = 20;
            s2.studentAddress = "Itahari";

            Console.WriteLine("Student 1 Details:");
            Console.WriteLine($"Name: {s1.studentName}");
            Console.WriteLine($"Age: {s1.studentAge}");
            Console.WriteLine($"Address: {s1.studentAddress}");
            Console.WriteLine();

            Console.WriteLine("Student 2 Details:");
            Console.WriteLine($"Name: {s2.studentName}");
            Console.WriteLine($"Age: {s2.studentAge}");
            Console.WriteLine($"Address: {s2.studentAddress}");
            Console.WriteLine();

            Console.WriteLine($"College Name (Static Field): {Student.collegeName}");

            // ---------------- CALCULATOR SECTION ----------------
            Console.WriteLine("\n--- Calculator Section ---\n");

            Calculator calc = new Calculator();
            calc.PrintWelcome();

            Console.WriteLine($"Addition = {calc.Add(10, 5)}");
            Console.WriteLine($"Multiplication = {calc.Multiply(6, 2)}");
            Console.WriteLine($"Multiplication (default) = {calc.Multiply(7)}");

            // ---------------- PARAMETER DEMO SECTION ----------------
            Console.WriteLine("\n--- ParameterDemo Section ---\n");

            ParameterDemo p = new ParameterDemo();

            // ref example
            int number = 20;
            Console.WriteLine($"Original number = {number}");
            p.Increase(ref number);
            Console.WriteLine($"After Increase(ref): {number}");

            // out example
            p.GetFullName(out string fullname);
            Console.WriteLine($"Full Name (out): {fullname}");

            // params example
            int sum = p.SumAll(5, 10, 15, 20);
            Console.WriteLine($"SumAll (params): {sum}");

            // ---------------- PLAYER SECTION ----------------
            Console.WriteLine("\n--- Player Section ---\n");

            // object using default constructor
            Player player1 = new Player();

            // object using parameterized constructor (values set during construction)
            Player player2 = new Player("Nikhil", 5, 100);

            Console.WriteLine("Player 1 Details:");
            Console.WriteLine($"Name: {player1.playerName}");
            Console.WriteLine($"Level: {player1.level}");
            Console.WriteLine($"Health: {player1.health}");
            Console.WriteLine();

            Console.WriteLine("Player 2 Details:");
            Console.WriteLine($"Name: {player2.playerName}");
            Console.WriteLine($"Level: {player2.level}");
            Console.WriteLine($"Health: {player2.health}");
            Console.WriteLine();

            // ---------------- DAYTYPE SECTION ----------------
            Console.WriteLine("\n--- DayType Section ---\n");
            Console.Write("Please enter the day (e.g. \"Sunday\"): ");
            string? inputDay = Console.ReadLine()?.Trim() ?? string.Empty;
            string lowerDay = inputDay.ToLowerInvariant();

            if (lowerDay == "friday" || lowerDay == "saturday")
                Console.WriteLine("It is: Weekend");
            else
                Console.WriteLine("It is: Weekday");

            // ---------------- BOOK (record) SECTION ----------------
            Console.WriteLine("\n--- Book Section ---\n");

            // create first book object
            Book book1 = new Book("The Hobbit", "J.R.R. Tolkien", 15.99);

            // create second book by using with-expression to change title and price
            Book book2 = book1 with { title = "The Hobbit: Revised", price = 12.99 };

            // print value of first object
            Console.WriteLine($"First book: {book1}");

            // deconstruct second object and print values
            var (title, author, price) = book2;
            Console.WriteLine("Second book deconstructed:");
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Author: {author}");
            Console.WriteLine($"Price: {price}");

            // ---------------- DEBUGGING SECTION ----------------
            // Question 3: see Debugging.RunDebuggingDemo for comments and explanation about integer division.
            Debugging.RunDebuggingDemo();
        }
    }
}
