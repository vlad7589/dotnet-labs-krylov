using System.Numerics;

namespace _03_generic_delegates_events;
internal class Program
{
    private static readonly Tracker<Parcel> _parcels = new();
    private static readonly List<StatusChangedEventArgs<Parcel>> _history = new();
    private static readonly List<Func<Parcel, decimal>?> _tariffList = new() 
    {
        null, // Standart
        p => 70m, // Fixed
        p => 100 + p.WeightKg * 60, // Express
        p => p.WeightKg * 40 * 0.8m // Promotional
    };

    static void Main(string[] args)
    {
        InitData();
        InitSubscriptions();

        bool isRunning = true;

        while (isRunning) 
        {
            int choice = ProcessMenu();
            
            switch(choice)
            {
                case 0: isRunning = false; break;
                case 1: HandleAdd(); break;
                case 2: HandleShow(); break;
                case 3: HandleChangeStatus(); break;
                case 4: HandleTariff(); break;
                case 5: HandleHistory(); break;
                default: break;    
            }
        }
    }

    private static void InitSubscriptions()
    {
        _parcels.StatusChanged += SendSMS; // Named method
        _parcels.StatusChanged += (sender, e) => _history.Add(e); // Lambda
    }

    private static void SendSMS(object? sender, StatusChangedEventArgs<Parcel> e)
    {
        Console.WriteLine($"[Event] SMS for {e.Item.Recipent}: parcel {e.Item.TrackingNumber} new status is {e.Item.Status}");
    }
    private static void HandleHistory()
    {
        Console.WriteLine("\n=== Shipment History ===");

        if (_history.Count == 0)
        {
            Console.WriteLine("History is empty.");
            return;
        }

        foreach (var entry in _history)
        {
            Console.WriteLine(
                $"{entry.Item.TrackingNumber} | " +
                $"{entry.Item.Recipent} | " +
                $"{entry.OldStatus} -> {entry.NewStatus}"
            );
        }
    }

    private static void HandleTariff()
    {
        Console.WriteLine("\n=== Chose Tariff ===");
        int tariffChoice = Read<int>("0. Standart\n1. Fixed\n2. Express\n3. Promotional \nYour choice: ", 0, 3);
        _parcels.SetTariff(_tariffList[tariffChoice]);
        HandleShow();
    }

    private static void HandleChangeStatus()
    {
        Console.WriteLine("\n=== Change Status ===");
        string trackingNumber = ReadNonEmpty("Tracking number: ");
        _parcels.AdvanceStatus(trackingNumber);
    }

    private static void HandleShow()
    {
        Console.WriteLine("\n=== List of Parcels ===");
        _parcels.ForEach(p => _parcels.ShowItem(p));
    }

    private static void HandleAdd()
    {
        Console.WriteLine("\n=== Add Parcel ===");
        decimal weigthKg = Read<decimal>("Weight of percel: ", 0, 100);
        string recipent = ReadNonEmpty("Recipent: ");

        _parcels.Add(new Parcel(weigthKg, ShipmentStatus.Created, recipent));
    }

    private static int ProcessMenu()
    {
        Console.WriteLine("\n=== Menu ===");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Add percel");
        Console.WriteLine("2. Show percels");
        Console.WriteLine("3. Change status of percel");
        Console.WriteLine("4. Chose tariff");
        Console.WriteLine("5. Showe history");

        return Read<int>("Your choice: ", 0, 5);
    }

    private static void InitData()
    {
        _parcels.Add(new Parcel(5.3m, ShipmentStatus.Created, "Cartman"));
        _parcels.Add(new Parcel(21, ShipmentStatus.InTransit, "Tony"));
    }

    static string ReadNonEmpty(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Value cannot be empty.");
        }
    }

    static T Read<T>(string message, T min, T max) where T : INumber<T> {
        
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (T.TryParse(input, null, out T? value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Incorect value. Write whole number in range [{min}, {max}].");
        }
    }
}
