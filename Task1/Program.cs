// Rijan Rai
using System;

public class Operators
{
    public static void Main(string[] args)
    {
        Operators op = new Operators();
        Console.WriteLine(op.add(7, 8));
        Console.WriteLine(op.subtract(7, 8));
        Console.WriteLine(op.multiply(7, 8));
        Console.WriteLine(op.divide(4, 2));
        Console.WriteLine(op.oddOrEven(9));
    }

    public int add(int a, int b)
    {
        return a + b;
    }

    public int subtract(int a, int b)
    {
        return a - b;
    }

    public int multiply(int a, int b)
    {
        return a * b;
    }

    public int divide(int a, int b)
    {
        return a / b;
    }

    public string oddOrEven(int num)
    {
        return (num % 2 == 0) ? "Even" : "Odd";
    }
}
