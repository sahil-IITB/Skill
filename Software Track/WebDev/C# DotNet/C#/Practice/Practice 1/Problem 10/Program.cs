Console.Write("Enter Meter Number : ");
string meterNumber = Console.ReadLine();

if(
    meterNumber.Length != 8 || 
    !meterNumber.StartsWith("MTR") ||
    !meterNumber.Substring(3).All(char.IsDigit)
) Console.WriteLine("Invalid meter");

else Console.WriteLine("Valid");