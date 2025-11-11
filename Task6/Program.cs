// Rijan Rai
using System;

class Program
{
    static void Main()
    {
        // ---------------------------------------------
        // 1️⃣ Exception Handling – Convert to Integer
        // ---------------------------------------------
        Console.WriteLine("1. Number Conversion with Exception Handling");

        try
        {
            Console.Write("Enter a number: ");
            string input = Console.ReadLine();
            int number = Convert.ToInt32(input);
            Console.WriteLine("You entered: " + number);
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid number format");
        }
        finally
        {
            Console.WriteLine("Program Executed");
        }

        Console.WriteLine("---------------------------------------------");

        // ---------------------------------------------
        // 2️⃣ Throw Exception – Password Validation
        // ---------------------------------------------
        Console.WriteLine("2. Password Length Validation");

        try
        {
            Console.Write("Enter your password: ");
            string password = Console.ReadLine();

            if (password.Length < 6)
            {
                throw new Exception("Password must be at least 6 characters.");
            }
            else
            {
                Console.WriteLine("Password satisfied the requirement");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine("---------------------------------------------");
        Console.WriteLine("Program Finished!");
    }
}