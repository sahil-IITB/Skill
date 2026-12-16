Console.Write("Enter Distance : ");
double distance = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("1. Kilometers(km)\n2. Meters(m)\n3. Centimeters(cm)");
int choice = Convert.ToInt32(Console.ReadLine());
Unit unit = (Unit)choice;


double KilometersToMeters(double dist)
{
    return dist * 1000;
}

double MetersToCentimeters(double dist)
{
    return dist * 100;
}

double KilometersToCentimeters(double dist)
{
    return MetersToCentimeters(KilometersToMeters(dist));
}

double CentimetersToMeters(double dist)
{
    return dist / 100;
}

double MetersToKilometers(double dist)
{
    return dist / 1000;
}

double CentimetersToKilometers(double dist)
{
    return MetersToKilometers(CentimetersToMeters(dist));
}

switch (unit)
{
    case Unit.Kilometers: Console.WriteLine($"{KilometersToMeters(distance)} meters");
                        Console.WriteLine($"{KilometersToCentimeters(distance)} cm");
                        break;
    case Unit.Meters: Console.WriteLine($"{MetersToCentimeters(distance)} cm");
                        Console.WriteLine($"{MetersToKilometers(distance)} km");
                        break;
    case Unit.Centimeters: Console.WriteLine($"{CentimetersToMeters(distance)} m");
                        Console.WriteLine($"{CentimetersToKilometers(distance)} km");
                        break;
    default: Console.WriteLine("Invalid");
            break;
}

enum Unit
{
    Kilometers = 1,
    Meters = 2,
    Centimeters = 3
}