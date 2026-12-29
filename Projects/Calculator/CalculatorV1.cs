using System;

public class CalculatorV1
    {
        public static void Main()
        {
            //Welcome message
            Console.WriteLine("Welcome to your Calculator!");

            //prompt user input
            Console.Write("Please enter the first number: ");
            string input1 = Console.ReadLine();
            Console.Write("Please enter the second number: ");
            string input2 = Console.ReadLine();

            //convert input to numbers
            
            double num1 = double.Parse(input1);
            double num2 = double.Parse(input2);

            //math operations

            double sum = num1 + num2;
            double difference = num1 - num2;
            double product = num1 * num2;

            //Display results
            Console.WriteLine($"The sum of {num1} and {num2} is: {sum}");
            Console.WriteLine($"The difference of {num1} and {num2} is: {difference}");
            Console.WriteLine($"The product of {num1} and {num2} is: {product}");

            //in case of 0

            if (num2 == 0)
            {
                Console.WriteLine("Cannot divide by Zero.");
            }

            else
            {

                double quotient = num1 / num2;
                Console.WriteLine($"The quotient of {num1} and {num2} is: {quotient}");

            }
        }
    }