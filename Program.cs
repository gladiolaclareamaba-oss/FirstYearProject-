
using System;
class Program
{
    static void Main()
    {
        int a = 10;
        int b = 5;

        int sum = Add(a,b);
        int difference = Subtract(a,b);
        int product = Multiply(a,b);
        int quotient = Divide(a,b);

        Console.WriteLine("Sum: " + sum);
        Console.WriteLine("Difference: " + difference);
        Console.WriteLine("Product: " + product);
        Console.WriteLine("Quotient: " + quotient);
    }

    static int Add(int a, int b)
    {
        return a + b;
    }

    static int Subtract(int a, int b)
    {
        return a - b;
    }

    static int Multiply(int a, int b)
    {
        return a * b;
    }

    static int Divide(int a, int b)
    {
        return a / b;
    }
}
