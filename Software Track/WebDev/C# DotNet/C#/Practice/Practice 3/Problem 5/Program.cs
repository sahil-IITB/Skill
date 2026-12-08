Console.WriteLine(TemperatureConverter.CelsiusToFahrenheit(0));
Console.WriteLine(TemperatureConverter.FahrenheitToCelsius(32));

class TemperatureConverter
{
    public static double CelsiusToFahrenheit(double celsius)
    {
        return 9/5 * celsius + 32;
    }

    public static double FahrenheitToCelsius(double fahrenheit)
    {
        return (fahrenheit - 32) * 9/5;
    }
}