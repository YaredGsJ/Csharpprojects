using System;

namespace expectionhandling
{
    internal class Program
    {
        // class member
        static void divisionByZero(int x, int y)
        {
            if (y == 0)
            {
                // creates a manual exception with a custom message
                throw new DivideByZeroException("Not possible to divide by zero");
            }

            // runs only when y is not zero
            Console.WriteLine(x / y);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Exception handling in C#: DivideByZeroException");

            // enclose the suspected code with a try block
            try
            {
                // calling the class method
                divisionByZero(12, 0);
            }
            catch (DivideByZeroException exdiv)
            {
                Console.WriteLine("NOT POSSIBLE TO DIVIDE BY ZERO");
                Console.WriteLine(exdiv.Message);
            }
            finally
            {
                // always runs, whether or not an exception occurs
                Console.WriteLine("Finally block executed");
            }
        }
    }
}
