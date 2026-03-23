using System;
using System.ComponentModel.Design;

class Program
{
    static void Main()
    {

        /* string reportTitle = "Monthly Sales Report";
        PrintUpperCase(reportTitle);

        string reportTitle2 = "Quarterly Sales Report";
        PrintUpperCase(reportTitle2);
        */

        // Calculator Loop
        bool running = true;

        while (running)
        {
            Console.WriteLine("\nChoose an operation (+, -, *, /) or 0 to exit:");
            string choice = Console.ReadLine();

            //user input choice among + - * /
            // double a = 1.0;
            // double b = 2.0;

            // prompt user to enter the first number
            Console.Write("Enter the first number: ");
            double a = Convert.ToDouble(Console.ReadLine());

            // ptompt user to enter the second number
            Console.Write("Enter the second number: ");
            double b = Convert.ToDouble(Console.ReadLine());

            if (choice == "+")
            {
                double addresult = Add(a, b);
                Console.WriteLine(addresult);
            }
            else if (choice == "-")
            {
                double minusresult = Minus(a, b);
                Console.WriteLine(minusresult);
            }
            else if (choice == "*")
            {
                double multiplyresult = Multiply(a, b);
                Console.WriteLine(multiplyresult);
            }
            else if (choice == "/")
            {
                double divideresult = Divide(a, b);
                Console.WriteLine(divideresult);
            }
            else if (choice == "0")
            {
                Console.WriteLine("Exit.");
                running = false;
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }
    }

    // functions in hint
    static void PrintUpperCase(string any)
    {
        Console.WriteLine(any.ToUpper());
    }

    static double Add(double x, double y)
    {
        double z = x + y;
        return z;
    }

    static double Minus(double x, double y)
    {
        double z = x - y;
        return z;
    }

    static double Multiply(double x, double y)
    {
        double z = x * y;
        return z;
    }

    static double Divide(double x, double y)
    {
        double z;
        if (y == 0)
        {
            Console.WriteLine("Error: Cannot divide by zero.");
            z = 0;
        }
        else
        {
            z = x / y;
        }
        return z;
    }
}