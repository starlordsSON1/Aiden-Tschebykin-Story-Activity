using System;

class RacingGame
{
    static Random rand = new Random();

    static void Main()
    {
        int wins = 0;
        int losses = 0;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Welcome to Console Racing Trail!\n");

            // Display stats
            Console.WriteLine($"Record: {wins} Wins / {losses} Losses\n");

            // Track selection
            int baseTime = SelectTrack();

            // Car selection
            Console.WriteLine("\nChoose your car:");
            Console.WriteLine("1. Speedster (High chance to win)");
            Console.WriteLine("2. Balanced (50/50 chance)");
            Console.WriteLine("3. Heavy Truck (Lower chance to win)");
            Console.WriteLine("4. Junker (Very low chance to win)");

            int choice = GetChoice();

            int lapTime = GenerateLapTime(choice, baseTime);

            Console.WriteLine("\nRacing...\n");
            System.Threading.Thread.Sleep(1500);

            DisplayTime(lapTime);

            if (lapTime <= baseTime)
            {
                Console.WriteLine("You WON the race!");
                wins++;
            }
            else
            {
                Console.WriteLine("You LOST the race...");
                losses++;
            }

            // Retry
            Console.WriteLine("\nDo you want to race again? (y/n)");
            string retry = Console.ReadLine().ToLower();

            if (retry != "y")
            {
                Console.WriteLine($"\nFinal Record: {wins} Wins / {losses} Losses");
                Console.WriteLine("Thanks for playing!");
                break;
            }
        }
    }

    static int SelectTrack()
    {
        Console.WriteLine("Choose your track:");
        Console.WriteLine("1. Short Track (1:00)");
        Console.WriteLine("2. Medium Track (2:30)");
        Console.WriteLine("3. Long Track (5:00)");

        int choice;
        while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 3)
        {
            Console.WriteLine("Please enter a valid option (1-3):");
        }

        switch (choice)
        {
            case 1: return 60;
            case 2: return 150;
            case 3: return 300;
            default: return 150;
        }
    }

    static int GetChoice()
    {
        int choice;
        while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 4)
        {
            Console.WriteLine("Please enter a valid option (1-4):");
        }
        return choice;
    }

    static int GenerateLapTime(int carChoice, int baseTime)
    {
        switch (carChoice)
        {
            case 1:
                return baseTime + rand.Next(-30, 10);

            case 2:
                return baseTime + rand.Next(-30, 31);

            case 3:
                return baseTime + rand.Next(-10, 30);

            case 4:
                return baseTime + rand.Next(0, 31);

            default:
                return baseTime;
        }
    }

    static void DisplayTime(int seconds)
    {
        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;

        Console.WriteLine($"Your lap time: {minutes}:{remainingSeconds:D2}");
    }
}