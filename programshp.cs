using System;

class Program
{
    static void Main()
    {
        // Initial greeting as required
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // Ask user to input package weight
        Console.Write("Enter package weight: ");
        double packageWeight = Convert.ToDouble(Console.ReadLine());

        // If weight exceeds 50, program must stop with a warning
        if (packageWeight > 50)
        {
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            return;  // Ends the execution
        }

        // Request width measurement from the user
        Console.Write("Enter package width: ");
        double packageWidth = Convert.ToDouble(Console.ReadLine());

        // Request height measurement from the user
        Console.Write("Enter package height: ");
        double packageHeight = Convert.ToDouble(Console.ReadLine());

        // Request length measurement from the user
        Console.Write("Enter package length: ");
        double packageLength = Convert.ToDouble(Console.ReadLine());

        // Calculate combined dimensions
        double combinedDimensions = packageWidth + packageHeight + packageLength;

        // If dimensions exceed 50 total, stop the program with an error message
        if (combinedDimensions > 50)
        {
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return; // Stop the program here
        }

        // Calculate the shipping quote
        // Formula: (width * height * length * weight) / 100
        double shippingCost = (packageWidth * packageHeight * packageLength * packageWeight) / 100;

        // Show the final quote to the user formatted as money
        Console.WriteLine($"Your estimated total for shipping this package is: ${shippingCost:F2}");
        Console.WriteLine("Thank you!");
    }
}
