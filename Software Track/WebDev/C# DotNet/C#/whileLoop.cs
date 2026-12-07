int i = 0;

while(i < 3)
{
    Console.WriteLine(i);
    i++;
}

while (true)
{
    Console.Write("Enter 'S' to stop the loop : ");
    string ch = Console.ReadLine();
    if(ch.ToUpper() == "S")
    {
        break;
    }
}