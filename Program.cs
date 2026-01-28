namespace MenuApp
{
    class Program
    {
        static void Main(string[] args)
        {
            bool keepRunning = true;

            while (keepRunning)
            {
                // Display the menu
                Console.WriteLine("\n=== MENU ===");
                Console.WriteLine("1. Say Hello");
                Console.WriteLine("2. Display Numbers 1-5");
                Console.WriteLine("3. Check Even or Odd");
                Console.WriteLine("4. Exit");
                Console.Write("\nEnter your choice (1-4): ");

                // Get user input
                string? input = Console.ReadLine();

                // Handle menu selection with switch statement
                switch (input)
                {
                    case "1":
                        SayHello();
                        break;

                    case "2":
                        DisplayNumbers();
                        break;

                    case "3":
                        CheckEvenOrOdd();
                        break;

                    case "4":
                        keepRunning = false;
                        DisplayGoodbye();
                        break;

                    default:
                        Console.WriteLine("\nError: Invalid menu option. Please enter a number between 1 and 4.");
                        break;
                }
            }
        }

        // Option 1: Display a friendly greeting
        static void SayHello()
        {
            Console.WriteLine("\nHello! Welcome to the Menu Application!");
            Console.WriteLine("Have a wonderful day!");
        }

        // Option 2: Display numbers 1-5 using a loop
        static void DisplayNumbers()
        {
            Console.WriteLine("\nDisplaying numbers 1-5:");
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine(i);
            }
        }

        // Option 3: Check if a number is even or odd
        static void CheckEvenOrOdd()
        {
            Console.Write("\nEnter an integer: ");
            string? input = Console.ReadLine();

            // Validate input
            if (int.TryParse(input, out int number))
            {
                // Use Boolean expression to check even or odd
                bool isEven = (number % 2 == 0);

                if (isEven)
                {
                    Console.WriteLine($"{number} is EVEN");
                }
                else
                {
                    Console.WriteLine($"{number} is ODD");
                }
            }
            else
            {
                Console.WriteLine("Error: Invalid input. Please enter a valid integer.");
            }
        }

        // Option 4: Display goodbye message
        static void DisplayGoodbye()
        {
            Console.WriteLine("\nThank you for using the Menu Application!");
            Console.WriteLine("Goodbye!");
        }
    }
}
