
using System;

class Person
{
    public string name;
    public int age;

    // Parent default constructor
    public Person()
    {
        name = "Unknown";
        age = 0;

        Console.WriteLine("Person Default Constructor");
    }

    // Parent parameterized constructor
    public Person(string n, int a)
    {
        name = n;
        age = a;

        Console.WriteLine("Person Parameterized Constructor");
    }
}

class Student : Person
{
    public int studentId;

    // Child default constructor
    public Student() : base()
    {
        studentId = 0;

        Console.WriteLine("Student Default Constructor");
    }

    // Child parameterized constructor
    public Student(string n, int a, int id) : base(n, a)
    {
        studentId = id;

        Console.WriteLine("Student Parameterized Constructor");
    }

    public void Display()
    {
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Student ID: " + studentId);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Student s1 = new Student();

        Console.WriteLine();

        Student s2 = new Student("Yared", 23, 00479);

        Console.WriteLine();

        s2.Display();
    }
}
