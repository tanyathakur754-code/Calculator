using System;
using System.Transactions;
namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter number 1:");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter number 2:");
            int num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Which operator do you want to use?");
            Console.WriteLine("Enter + for Addition");
            Console.WriteLine("Enter - for Subtraction");
            Console.WriteLine("Enter * for Multiplication");
            Console.WriteLine("Enter / for Division");
            Console.WriteLine("Enter % for Remainder");
            string Operator = Console.ReadLine();
            switch (Operator)
            {
                case "+":
                    Console.WriteLine("Result = " + (num1 + num2));
                    break;
                case "-":
                    Console.WriteLine("Result = " + (num1 - num2));
                    break;
                case "*":
                    Console.WriteLine("Result = " + (num1 * num2));
                    break;
                case "/":
                    Console.WriteLine("Result = " + (num1 / num2));
                    break;

                case "%":
                    Console.WriteLine("Result = " + (num1 % num2));
                    break;
                default:
                    Console.WriteLine("Enter Valid Value");
                    break;

            }
        }
    }
}