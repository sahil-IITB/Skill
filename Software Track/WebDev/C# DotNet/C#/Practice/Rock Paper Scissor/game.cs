string userChoice;
string compChoice;
bool userWin;

do
{
    do
    {
        Console.WriteLine("Choose Rock | Paper | Scissor : ");
        userChoice = Console.ReadLine().ToUpper();
    }while(userChoice != "ROCK" && userChoice != "PAPER" && userChoice != "SCISSOR");

    do
    {
        Random random = new Random();
        switch (random.Next(1, 4))
        {
            case 1: compChoice = "Rock";
                    break;
            case 2: compChoice = "Paper";
                    break;
            case 3: compChoice = "Scissor";
                    break;
            default: compChoice = "";
                    break;
        }
    }while(compChoice == "");

    Console.WriteLine($"Your Choice : {userChoice}");
    Console.WriteLine($"Comp Choice : {compChoice}");

    if(userChoice == compChoice)
    {
        Console.WriteLine("Its a Draw");
    }
    else
    {
        userWin = 
            (userChoice == "ROCK" && compChoice == "PAPER") || 
            (userChoice == "PAPER" && compChoice == "SCISSOR") ||
            (userChoice == "SCISSOR" && compChoice == "ROCK")
            ? false : true;
        if(userWin) Console.WriteLine("You Won");
        else Console.WriteLine("You Lose");
    }


    Console.WriteLine("Continue Playing Y/N : ");
}while(Console.ReadLine().ToUpper() == "Y");