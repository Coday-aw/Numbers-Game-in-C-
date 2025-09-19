using System;

namespace NumbersGame
{
    public class Program
    {
        static void Main(string[] args)
        {

            Random random = new Random();
            int number = random.Next(1, 20);
            Console.WriteLine("Välkommen! Jag tänker på ett nummer. Kan du gissa vilket? Du får fem försök.");

            for (int attempts = 1; attempts <= 5; attempts++)
            {
                Console.Write("Gissning {0}: ", attempts);
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input) || !int.TryParse(input, out int guess))
                {
                    Console.WriteLine("Ogiltig inmatning, försök igen.");
                    attempts--;
                    continue;
                }

                int result = CheckGuess(number, guess);
                if (result == 1)
                {
                    Console.WriteLine("Tyvärr, du gissade för högt!");
                }
                else if (result == -1)
                {
                    Console.WriteLine("Tyvärr, du gissade för lågt!");
                }
                else if (result == 0)
                {

                    Console.WriteLine("Wohoo! Du klarade det på " + attempts + " försök." + " numret var " + number);
                    break;
                }
                else
                {
                    Console.WriteLine("Tyvärr, du lyckades inte gissa talet på fem försök!");
                    break;
                }
            }

        }

        static int CheckGuess(int targetNumber, int userGuess)
        {
            if (targetNumber < userGuess)
            {
                return 1;
            }
            else if (targetNumber > userGuess)
            {
                return -1;
            }
            else
            {
                return 0;
            }
        }
    }
}
