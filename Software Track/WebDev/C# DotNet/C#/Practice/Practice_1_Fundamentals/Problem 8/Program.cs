const string password = "abc@123";
int attempts = 3;
string userInput;


do
{
    Console.Write("Enter Password : ");
    userInput = Console.ReadLine();
    attempts--;

    if(userInput == password)
    {
        Console.WriteLine("Correct Password");
        break;
    } 
    else
    {
        Console.WriteLine($"Incorrect Password {attempts} attempts left");    
    }

}while(attempts != 0);

if(attempts == 0) Console.WriteLine("Account Locked");