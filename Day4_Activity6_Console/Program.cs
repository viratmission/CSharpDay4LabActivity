namespace Day4_Activity6_Console
{
  class Program
    {
        public static void Main(string[] args)
        {


            double fahrenheit =TempConverter.CelsiusToFahrenheit(25);
            double celsius = TempConverter.FahrenheitToCelsius(77);
            Console.WriteLine("25 Celsius = " + fahrenheit + " Fahrenheit");
            Console.WriteLine("77 Fahrenheit = " + celsius + " Celsius");
        }

    }
    public static class TempConverter
    {
        public static double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }
        public static double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }
    }
}
