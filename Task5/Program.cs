// Rijan Rai
using System;

class Program
{
    static void Main()
    {

        // 1️⃣ For Loop – Sum from 1 to N

        Console.WriteLine("1. Sum from 1 to N using for loop");
        Console.Write("Enter a number (N): ");
        int N = Convert.ToInt32(Console.ReadLine());

        int sum = 0;
        for (int j = 1; j <= N; j++)
        {
            sum += j;
        }
        Console.WriteLine("Sum from 1 to " + N + " = " + sum);
        Console.WriteLine("---------------------------------------------");


        // 2️⃣ While Loop – Skip multiples of 4 and stop at 15

        Console.WriteLine("2. Printing numbers from 1 to 20 using while loop");
        Console.WriteLine("   (Skip multiples of 4, stop when number is 15)");

        int k = 1;
        while (k <= 20)
        {
            if (k % 4 == 0)
            {
                k++;
                continue; // Skip multiples of 4
            }

            if (k == 15)
                break; // Stop when number is 15

            Console.Write(k + " ");
            k++;
        }
        Console.WriteLine("\n---------------------------------------------");

        // 3️⃣ Foreach Loop – Sum of all elements in an array
        Console.WriteLine("3. Sum of elements in an array using foreach loop");

        int[] numbers = { 2, 4, 6, 8, 10 };
        int arraySum = 0;

        foreach (int num in numbers)
        {
            arraySum += num;
        }

        Console.WriteLine("Array elements: " + string.Join(", ", numbers));
        Console.WriteLine("Sum of array elements = " + arraySum);

        Console.WriteLine("---------------------------------------------");
        Console.WriteLine("Program Finished!");
    }
}