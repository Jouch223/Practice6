using System;

namespace ProgrammingBasicsLab
{
    class Program
    {
        static void Main(string[] args)
        {
            // Lab Exercise 1: For loop
            Console.WriteLine("Lab Exercise 1: For loop output");
            ForLoopExercise();
            Console.WriteLine();

            // Lab Exercise 2: While loop
            Console.WriteLine("Lab Exercise 2: While loop output");
            WhileLoopExercise();
            Console.WriteLine();

            // Lab Exercise 3: Do While loop
            Console.WriteLine("Lab Exercise 3: Do While loop output");
            DoWhileLoopExercise();
            Console.WriteLine();

            // Lab Exercise 4: Numbers divisible by 3 and 4
            Console.WriteLine("Lab Exercise 4: Numbers divisible by 3 and 4 (0-100)");
            DivisibleByThreeAndFour();
            Console.WriteLine();

            // Lab Exercise 5: Problem analysis
            Console.WriteLine("Lab Exercise 5: Problem analysis");
            AnalyzeLoopProblem();
            Console.WriteLine();

            // Lab Exercise 6: Car class demonstration
            Console.WriteLine("Lab Exercise 6: Car class demonstration");
            CarClassDemo();
            Console.WriteLine();

            // Lab Exercise 7: Calculator with exception handling
            Console.WriteLine("Lab Exercise 7: Calculator with exception handling");
            CalculatorWithExceptionHandling();
        }

        // Lab Exercise 1: Output 0-10 using for loop
        static void ForLoopExercise()
        {
            // For loop: initialize i=0, condition i<=10, increment i++
            for (int i = 0; i <= 10; i++)
            {
                Console.Write(i);
                if (i < 10) Console.Write(","); // Add comma except for last number
            }
            Console.WriteLine();
        }

        // Lab Exercise 2: Output 0-10 using while loop
        static void WhileLoopExercise()
        {
            int i = 0;
            // While loop: continue while condition is true
            while (i <= 10)
            {
                Console.Write(i);
                if (i < 10) Console.Write(",");
                i++; // Don't forget to increment to avoid infinite loop
            }
            Console.WriteLine();
        }

        // Lab Exercise 3: Output 0-10 using do while loop
        static void DoWhileLoopExercise()
        {
            int i = 0;
            // Do while: execute at least once, then check condition
            do
            {
                Console.Write(i);
                if (i < 10) Console.Write(",");
                i++;
            } while (i <= 10);
            Console.WriteLine();
        }

        // Lab Exercise 4: Output numbers divisible by both 3 and 4 (0-100)
        static void DivisibleByThreeAndFour()
        {
            // Numbers divisible by both 3 and 4 are divisible by 12 (LCM of 3 and 4)
            for (int i = 0; i <= 100; i++)
            {
                if (i % 3 == 0 && i % 4 == 0) // Check divisibility by both 3 and 4
                {
                    Console.Write(i + " ");
                }
            }
            Console.WriteLine();
        }

        // Lab Exercise 5: Analyze the problem with the given loop
        static void AnalyzeLoopProblem()
        {
            /*
            PROBLEM ANALYSIS:
            The original code:
            do
            {
                Result += 1;
            } while (Result >= 0);

            Issues:
            1. Variable 'Result' is not declared or initialized
            2. This creates an infinite loop because Result starts at 0 and keeps increasing
               (0, 1, 2, 3, ...), so condition Result >= 0 is always true
            3. Eventually this will cause integer overflow, but it will run for a long time
            */

            Console.WriteLine("Problem: Infinite loop and undeclared variable");
            Console.WriteLine("1. Variable 'Result' is not declared");
            Console.WriteLine("2. Infinite loop: condition is always true");
            Console.WriteLine("3. Eventually causes integer overflow");

            // Demonstration of corrected version
            int Result = 0;
            int counter = 0; // Safety counter to prevent actual infinite loop
            Console.WriteLine("Corrected version with safety limit:");
            do
            {
                Result += 1;
                counter++;
                Console.Write(Result + " ");
            } while (Result >= 0 && counter < 10); // Added safety condition
            Console.WriteLine();
        }

        // Lab Exercise 6: Car class demonstration
        static void CarClassDemo()
        {
            // Create car objects using constructor
            Car car1 = new Car("Toyota", "Camry", "Blue", "ABC123");
            Car car2 = new Car("Honda", "Civic", "Red", "XYZ789");

            // Display car information
            Console.WriteLine(car1.GetCarInfo());
            Console.WriteLine(car2.GetCarInfo());

            // Test properties
            Console.WriteLine($"Car1 Registration (ReadOnly): {car1.Registration}");
            Console.WriteLine($"Car1 Make: {car1.Make}");

            // Try to change make (valid)
            car1.Make = "Ford";
            Console.WriteLine($"After change - Car1 Make: {car1.Make}");

            // Try to change make with empty value (should be rejected)
            car1.Make = "";
            Console.WriteLine($"After empty change - Car1 Make: {car1.Make}");
        }

        // Lab Exercise 7: Calculator with exception handling
        static void CalculatorWithExceptionHandling()
        {
            Console.WriteLine("Simple Calculator with Exception Handling");
            Console.WriteLine("Enter 'exit' to quit the calculator");

            while (true)
            {
                try
                {
                    Console.Write("Enter first number: ");
                    string input1 = Console.ReadLine();

                    // Check for exit command
                    if (input1?.ToLower() == "exit") break;

                    Console.Write("Enter operator (+, -, *, /): ");
                    string opInput = Console.ReadLine();
                    if (opInput?.ToLower() == "exit") break;

                    Console.Write("Enter second number: ");
                    string input2 = Console.ReadLine();
                    if (input2?.ToLower() == "exit") break;

                    // Input validation using if/else (Prevention method)
                    if (!double.TryParse(input1, out double a))
                    {
                        Console.WriteLine("Error: First input is not a valid number!");
                        continue;
                    }

                    if (!double.TryParse(input2, out double b))
                    {
                        Console.WriteLine("Error: Second input is not a valid number!");
                        continue;
                    }

                    if (string.IsNullOrEmpty(opInput) || !IsValidOperator(opInput[0]))
                    {
                        Console.WriteLine("Error: Invalid operator! Use +, -, *, or /");
                        continue;
                    }

                    char c = opInput[0];

                    // Perform calculation with exception handling
                    double result = CalculateWithExceptionHandling(a, b, c);
                    Console.WriteLine($"{a} {c} {b} = {result}");

                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"Math Error: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Input Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected Error: {ex.Message}");
                }
                finally
                {
                    // This block always executes, useful for cleanup
                    Console.WriteLine("--- Calculation completed ---");
                }
            }
        }

        // Helper method to validate operator
        static bool IsValidOperator(char op)
        {
            return op == '+' || op == '-' || op == '*' || op == '/';
        }

        // Method demonstrating multiple exception handling
        static double CalculateWithExceptionHandling(double a, double b, char op)
        {
            try
            {
                switch (op)
                {
                    case '+':
                        return a + b;
                    case '-':
                        return a - b;
                    case '*':
                        return a * b;
                    case '/':
                        // This will throw DivideByZeroException if b is 0
                        if (b == 0)
                        {
                            throw new DivideByZeroException("Cannot divide by zero!");
                        }
                        return Math.Round(a / b, 2);
                    default:
                        throw new ArgumentException("Invalid operator");
                }
            }
            catch (DivideByZeroException)
            {
                // Re-throw with custom message
                throw new DivideByZeroException("Division by zero is not allowed.");
            }
        }
    }

    // Lab Exercise 6: Car class definition
    public class Car
    {
        // Private data members
        private string _make;
        private string _model;
        private string _colour;
        private string _registrationNumber;

        // Constructor to initialize all data members
        public Car(string make, string model, string colour, string registrationNumber)
        {
            _make = make;
            _model = model;
            _colour = colour;
            _registrationNumber = registrationNumber;
        }

        // ReadOnly property for registration (get only)
        public string Registration
        {
            get { return _registrationNumber; }
        }

        // Property for make with validation
        public string Make
        {
            get { return _make; }
            set
            {
                // Set only if value is not null or empty
                if (!string.IsNullOrEmpty(value))
                {
                    _make = value;
                }
                // Else keep the current value (do nothing)
            }
        }

        // Properties for other fields (can add similar validation)
        public string Model
        {
            get { return _model; }
            set { _model = value; }
        }

        public string Colour
        {
            get { return _colour; }
            set { _colour = value; }
        }

        // Method to output car data as string
        public string GetCarInfo()
        {
            return $"Car: {_make} {_model}, Colour: {_colour}, Registration: {_registrationNumber}";
        }
    }
}