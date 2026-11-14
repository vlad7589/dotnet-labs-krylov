class Program
{
    private const double MILES_KM = 1.609344;
    private const double POUNDS_KG = 0.45359237;
    static void Main(string[] args)
    {
        bool isRunning = true;

        while (isRunning)
        {
            int choice = processInput();

            isRunning = choice switch
            {
                1 => KmToMiles(),
                2 => MilesToKm(),
                3 => KgToPounds(),
                4 => PoundsToKg(),
                5 => CelsiusToFahrenheit(),
                6 => FahrenheitToCelsius(),
                0 => false,
                _ => true
            };
        }
    }

    private static bool KmToMiles()
    {
        double km = ReadDouble("Km: ", 0, double.MaxValue);
        double miles = Math.Round(km / MILES_KM, 2);
        Console.WriteLine($"{km} km = {miles} miles");
        
        return true;
    }

    private static bool MilesToKm()
    {
        double miles = ReadDouble("Miles: ", 0, double.MaxValue);
        double km = Math.Round(miles * MILES_KM, 2);
        Console.WriteLine($"{miles} miles = {km} km");

        return true;
    }

    private static bool KgToPounds()
    {
        double kg = ReadDouble("Kg: ", 0, double.MaxValue);
        double pounds = Math.Round(kg / POUNDS_KG, 2);
        Console.WriteLine($"{kg} kg = {pounds} pounds");

        return true;
    }
    private static bool PoundsToKg()
    {
        double pounds = ReadDouble("Pounds: ", 0, double.MaxValue);
        double kg = Math.Round(pounds * POUNDS_KG, 2);
        Console.WriteLine($"{pounds} pounds = {kg} kg");

        return true;
    }

    private static bool CelsiusToFahrenheit()
    {
        double celsius = ReadDouble("°C: ", -273.15, double.MaxValue);
        double fahrenheit = Math.Round(celsius * 9 / 5 + 32, 2);
        Console.WriteLine($"{celsius} °C = {fahrenheit} °F");

        return true;
    }

    private static bool FahrenheitToCelsius()
    {
        double fahrenheit = ReadDouble("°F: ", -459.67, double.MaxValue);
        double celsius = Math.Round((fahrenheit - 32) * 5 / 9, 2);
        Console.WriteLine($"{fahrenheit} °F = {celsius} °C");

        return true;
    }


    private static int processInput()
    { 
        Console.WriteLine("\n=== Menu ===");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Km -> Miles");
        Console.WriteLine("2. Miles -> Km");
        Console.WriteLine("3. Kg -> Pounds");
        Console.WriteLine("4. Pounds -> Kg");
        Console.WriteLine("5. °C -> °F");
        Console.WriteLine("6. °F -> °C");

        return ReadInt("Your choice: ", 0, 6);
    }

    private static int ReadInt(string message, int min, int max)
    {
        while (true)
        {
            Console.WriteLine(message);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Incorect value. Write whole number in range [{min}, {max}].");
        }
    }

    private static double ReadDouble(string message, double min, double max)
    {
        while (true)
        {
            Console.WriteLine(message);
            string? input = Console.ReadLine();

            if (double.TryParse(input, out double value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Incorect value. Write whole number in range [{min}, {max}].");
        }
    }
}