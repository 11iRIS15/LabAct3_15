using System;

class Activity15
{
    static void Main()
    {
        int[] luckyNumbers = new int[20];
        int[] winningNumbers = { 5, 12, 23, 34, 45 }; // predefined winning numbers

        for (int i = 0; i < 20; i++)
        {
            int number;
            while (true)
            {
                Console.Write($"Enter lucky number #{i + 1} (1–99): ");
                number = int.Parse(Console.ReadLine());

                if (number >= 1 && number <= 99)
                    break;
                else
                    Console.WriteLine("Invalid number. Try again.");
            }

            luckyNumbers[i] = number;
        }

        Console.WriteLine("\nLucky Draw Results:");
        for (int i = 0; i < 20; i++)
        {
            bool isWinner = false;
            foreach (int win in winningNumbers)
            {
                if (luckyNumbers[i] == win)
                {
                    isWinner = true;
                    break;
                }
            }

            if (isWinner)
                Console.WriteLine($"User #{i + 1}: {luckyNumbers[i]} → 🎉 WINNER!");
            else
                Console.WriteLine($"User #{i + 1}: {luckyNumbers[i]} → Not a winner.");
        }
    }
}
