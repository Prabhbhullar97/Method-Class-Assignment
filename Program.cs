// See https://aka.ms/new-console-template for more information
using System;

namespace MethodAssignment
{
    // 1. Create a class
    public class MathOp
    {
        // 1. Create a void method that takes two integers as parameters
        public void PerformOperation(int firstNumber, int secondNumber)
        {
            // 1. Perform a math operation on the first integer
            int result = firstNumber + 10;

            // 1. Display the second integer to the screen
            Console.WriteLine("The value of the second parameter is: " + secondNumber);
            
            // Optional: Showing the result of the first number operation
            // Console.WriteLine("The first number plus 10 is: " + result);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 2. Instantiate the class
            MathOp mathObj = new MathOp();

            // 3. Call the method in the class, passing in two numbers (Positional arguments)
            Console.WriteLine("Calling method with positional arguments:");
            mathObj.PerformOperation(5, 25);

            // 4. Call the method in the class, specifying the parameters by name (Named arguments)
            Console.WriteLine("\nCalling method with named arguments:");
            mathObj.PerformOperation(firstNumber: 100, secondNumber: 200);

            // Keeps the console window open until a key is pressed
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}