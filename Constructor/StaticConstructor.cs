using System;

class Program
{
    // Static Constructor
    static Program()
    {
        Console.WriteLine("Static Constructor");
    }

    // Instance Constructor
    public Program(int i)
    {
        Console.WriteLine("Instance Constructor " + i);
    }

    // Instance Method
    public string program_detail(string name, int id)
    {
        return "Name: " + name + " id: " + id;
    }

    static void Main(string[] args)
    {
        // First object
        Program obj = new Program(1);

        Console.WriteLine(
            obj.program_detail("Program1", 1));

        // Second object
        Program obj1 = new Program(2);

        Console.WriteLine(
            obj1.program_detail("Lab Section Program", 2));
    }
}