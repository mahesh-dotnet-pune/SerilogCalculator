using System;
using Serilog;

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Configure Serilog
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()               // Logs to the console
            .WriteTo.File("logs/calculator.log", rollingInterval: RollingInterval.Day)  // Logs to a file with daily rolling
            .CreateLogger();

        // Step 2: Greet the user
        Log.Information("Welcome to the Serilog-powered Calculator!");

        try
        {
            // Step 3: Get user inputs
            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Log.Information("User entered first number: {Num1}", num1);

            Console.Write("Enter an operator (+, -, *, /): ");
            string operation = Console.ReadLine();
            Log.Information("User entered operator: {Operation}", operation);

            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Log.Information("User entered second number: {Num2}", num2);

            // Step 4: Perform calculation
            double result = PerformCalculation(num1, num2, operation);

            // Step 5: Output result
            Console.WriteLine($"Result: {result}");
            Log.Information("Calculation result: {Result}", result);
        }
        catch (Exception ex)
        {
            // Log the exception
            Log.Error(ex, "An error occurred during the calculation.");
        }
        finally
        {
            // Ensure that all log entries are flushed
            Log.CloseAndFlush();
        }
    }

    static double PerformCalculation(double num1, double num2, string operation)
    {
        double result = 0;

        switch (operation)
        {
            case "+":
                result = num1 + num2;
                Log.Information("Performed addition: {Num1} + {Num2} = {Result}", num1, num2, result);
                break;
            case "-":
                result = num1 - num2;
                Log.Information("Performed subtraction: {Num1} - {Num2} = {Result}", num1, num2, result);
                break;
            case "*":
                result = num1 * num2;
                Log.Information("Performed multiplication: {Num1} * {Num2} = {Result}", num1, num2, result);
                break;
            case "/":
                if (num2 == 0)
                {
                    throw new DivideByZeroException("Cannot divide by zero.");
                }
                result = num1 / num2;
                Log.Information("Performed division: {Num1} / {Num2} = {Result}", num1, num2, result);
                break;
            default:
                throw new InvalidOperationException("Invalid operator.");
        }

        return result;
    }
}
