using System;

class Program
{
    // Private Constructor
    private Program()
    {
    }

    // Static variable
    public static int count_prog;

    // Static method
    public static int program_Count()
    {
        return ++count_prog;
    }

    static void Main(string[] args)
    {
        // Accessing without creating an object
        Program.count_prog = 99;

        Program.program_Count();

        Console.WriteLine(Program.count_prog);

        Program.program_Count();

        Console.WriteLine(Program.count_prog);
    }
}