using System;

// Assignment 2.2.2
// Show method overloading by using assigned calculations from assignment

class Maths
{
    // Add two integers
    public static int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    // Add three decimals
    public static decimal Add(decimal num1, decimal num2, decimal num3)
    {
        return num1 + num2 + num3;
    }

    // Multiply two numbers
    public static float Multiply(float num1, float num2)
    {
        return num1 * num2;
    }

    // Multiply three numbers
    public static float Multiply(float num1, float num2, float num3)
    {
        return num1 * num2 * num3;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Choose an operation:");
        Console.WriteLine("1. Add two integers");
        Console.WriteLine("2. Add three decimals");
        Console.WriteLine("3. Multiply two numbers");
        Console.WriteLine("4. Multiply three numbers");

        string choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.Write("Enter the first integer: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the second integer: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Answer: " + Maths.Add(num1, num2));
        }
        else if (choice == "2")
        {
            Console.Write("Enter the first decimal: ");
            decimal num1 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter the second decimal: ");
            decimal num2 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter the third decimal: ");
            decimal num3 = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Answer: " + Maths.Add(num1, num2, num3));
        }
        else if (choice == "3")
        {
            Console.Write("Enter the first number: ");
            float num1 = Convert.ToSingle(Console.ReadLine());

            Console.Write("Enter the second number: ");
            float num2 = Convert.ToSingle(Console.ReadLine());

            Console.WriteLine("Answer: " + Maths.Multiply(num1, num2));
        }
        else if (choice == "4")
        {
            Console.Write("Enter the first number: ");
            float num1 = Convert.ToSingle(Console.ReadLine());

            Console.Write("Enter the second number: ");
            float num2 = Convert.ToSingle(Console.ReadLine());

            Console.Write("Enter the third number: ");
            float num3 = Convert.ToSingle(Console.ReadLine());

            Console.WriteLine("Answer: " + Maths.Multiply(num1, num2, num3));
        }
    }
}