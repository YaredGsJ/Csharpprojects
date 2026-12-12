
using System;

class Program
{
    // Method with two parameters
    public int Add(int a, int b)
    {
        int sum = a + b;
        return sum;
    }

    // Method with three parameters
    public int Add(int a, int b, int c)
    {
        int sum = a + b + c;
        return sum;
    }

    static void Main(string[] args)
    {
        Program ob = new Program();

        int sum1 = ob.Add(1, 2);
        Console.WriteLine("Sum of two integers: " + sum1);

        int sum2 = ob.Add(1, 2, 3);
        Console.WriteLine("Sum of three integers: " + sum2);
    }
}
