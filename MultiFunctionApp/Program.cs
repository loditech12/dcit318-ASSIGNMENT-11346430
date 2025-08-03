using System;

bool exit = false;

while (!exit)
{
    Console.WriteLine("Select an Application:");
    Console.WriteLine("1. Grade Calculator");
    Console.WriteLine("2. Ticket Price Calculator");
    Console.WriteLine("3. Triangle Type Identifier");
    Console.WriteLine("4. Exit");
    Console.Write("Enter your choice (1-4): ");
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
    string choice = Console.ReadLine();
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

    switch (choice)
    {
        case "1":
            GradeCalculator();
            break;
        case "2":
            TicketPriceCalculator();
            break;
        case "3":
            TriangleTypeIdentifier();
            break;
        case "4":
            exit = true;
            break;
        default:
            Console.WriteLine("Invalid option. Press Enter to try again.");
            Console.ReadLine();
            break;
    }
}

void GradeCalculator()
{
    Console.Clear();
    Console.WriteLine("GRADE CALCULATOR");

    Console.Write("Enter your numerical grade (0 - 100): ");
    if (int.TryParse(Console.ReadLine(), out int grade))
    {
        if (grade >= 90)
            Console.WriteLine("Your letter grade is: A");
        else if (grade >= 80)
            Console.WriteLine("Your letter grade is: B");
        else if (grade >= 70)
            Console.WriteLine("Your letter grade is: C");
        else if (grade >= 60)
            Console.WriteLine("Your letter grade is: D");
        else if (grade >= 0)
            Console.WriteLine("Your letter grade is: F");
        else
            Console.WriteLine("Grade cannot be negative.");
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter a number.");
    }

    Pause();
}

void TicketPriceCalculator()
{
    Console.Clear();
    Console.WriteLine("TICKET PRICE CALCULATOR");

    Console.Write("Enter your age: ");
    if (int.TryParse(Console.ReadLine(), out int age))
    {
        if (age < 0)
        {
            Console.WriteLine("Age cannot be negative.");
        }
        else if (age <= 12 || age >= 65)
        {
            Console.WriteLine("Your ticket price is: GHC7");
        }
        else
        {
            Console.WriteLine("Your ticket price is: GHC10");
        }
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter a valid age.");
    }

    Pause();
}

void TriangleTypeIdentifier()
{
    Console.Clear();
    Console.WriteLine("TRIANGLE TYPE IDENTIFIER");

    Console.Write("Enter side A: ");
    bool isValidA = double.TryParse(Console.ReadLine(), out double a);
    Console.Write("Enter side B: ");
    bool isValidB = double.TryParse(Console.ReadLine(), out double b);
    Console.Write("Enter side C: ");
    bool isValidC = double.TryParse(Console.ReadLine(), out double c);

    if (isValidA && isValidB && isValidC && a > 0 && b > 0 && c > 0)
    {
        if (a + b > c && a + c > b && b + c > a)
        {
            if (a == b && b == c)
                Console.WriteLine("This is an Equilateral triangle.");
            else if (a == b || a == c || b == c)
                Console.WriteLine("This is an Isosceles triangle.");
            else
                Console.WriteLine("This is a Scalene triangle.");
        }
        else
        {
            Console.WriteLine("The given sides do not form a valid triangle.");
        }
    }
    else
    {
        Console.WriteLine("Invalid input. All sides must be positive numbers.");
    }

    Pause();
}

void Pause()
{
    Console.WriteLine("\nPress Enter to return to the main menu...");
    Console.ReadLine();
}

