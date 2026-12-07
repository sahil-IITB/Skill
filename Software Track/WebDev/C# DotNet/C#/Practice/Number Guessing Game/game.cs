const int min = 1;
const int max = 100;
int guess;
int guesses;
string choice;

do
{
    guesses = 0;
    Random random = new Random();
    int number = random.Next(min, max);

    while (true)
    {
        do
        {
            Console.WriteLine("Guess you number : ");
            guess = Convert.ToInt32(Console.ReadLine());
        }while(guess <= 0 && guess >= 100);
        
        guesses++;
        
        if(guess == number)
        {
            Console.WriteLine($"You Guessed Correctly in {guesses} guesses.");
            break;
        }
        else if(guess > number)
        {
            Console.WriteLine("Number is smaller than the guess");
        }
        else
        {
            Console.WriteLine("Number is larger than the guess");
        }
    }

    Console.WriteLine("Do you want to play again (Y/N) : ");
    choice = Console.ReadLine().ToUpper();
}while(choice == "Y");

