 // Parameterized Constructor example
using System;

class Program
{
    string name;
    int id;

    // Parameterized Constructor
    Program(string name, int id)
    {
        this.name = name;
        this.id = id;
    }

    static void Main(string[] args)
    {
        Program prog = new Program("Regular", 1);

        Console.WriteLine("ProgramName = " + prog.name);
        Console.WriteLine("ProgId = " + prog.id);
    }
}