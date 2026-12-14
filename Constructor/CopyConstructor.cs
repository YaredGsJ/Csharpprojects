using System;

class Program
{
    string month;
    int year;

    // Parameterized Constructor
    Program(string month, int year)
    {
        this.month = month;
        this.year = year;
    }

    // Copy Constructor
    Program(Program s)
    {
        month = s.month;
        year = s.year;
    }

    // Property
    public string Details
    {
        get
        {
            return "Month: " + month +
                   "\nYear: " + year;
        }
    }

    static void Main()
    {
        // First object
        Program p1 = new Program("June", 2018);

        // Copy values from p1 to p2
        Program p2 = new Program(p1);

        Console.WriteLine(p2.Details);
    }
}