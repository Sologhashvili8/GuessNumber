//რიცხვის გამოცნობის თამაში


int minNumber = 1;
int maxNumber = 100;


Random random = new Random();
int secretNumber = random.Next(minNumber, maxNumber + 1);


int attempts = 0;

Console.WriteLine("Number Guesser");
Console.WriteLine("Guess a number between " + minNumber + " and " + maxNumber);
Console.WriteLine();


while (true)
{
    Console.Write("Your guess: ");
    string input = Console.ReadLine();

    
    try
    {
        int guess = Convert.ToInt32(input);


        attempts++;

        
        if (guess == secretNumber)
        {
            Console.WriteLine("Correct! You guessed the number in " + attempts + " attempts.");
            break;
        }
        else if (guess < secretNumber)
        {
            
            Console.WriteLine("Too low! Try a higher number.");
        }
        else
        {
            
            Console.WriteLine("Too high! Try a lower number.");
        }
    }
    catch
    {
        Console.WriteLine("Please enter a valid number.");
    }

    Console.WriteLine();
}
