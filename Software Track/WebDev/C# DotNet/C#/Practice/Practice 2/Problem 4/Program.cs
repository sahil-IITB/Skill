Console.Write("Enter First Name : ");
string fname = Console.ReadLine().Trim();

Console.Write("Enter Last Name : ");
string lname = Console.ReadLine().Trim();

Console.Write("Enter Birth Year : ");
string birthYear = Console.ReadLine().Trim();

string userName = string.Concat(fname, lname, birthYear);

Console.WriteLine($"UserName : {userName}");

