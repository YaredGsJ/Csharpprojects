// Default Constructor
using System;

class Program
{
    int num;
    string name;

    // Default Constructor
    Program()
    {
        Console.WriteLine("Default Constructor Called");
    }

    static void Main(string[] args)
    {
        Program obj = new Program();

        Console.WriteLine("Name: " + obj.name);
        Console.WriteLine("Number: " + obj.num);
    }
}