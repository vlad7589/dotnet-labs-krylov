namespace _03_generic_delegates_events;

internal class Parcel : IShipment
{
    public static long id = 0;
    public string TrackingNumber { get; }

    public decimal WeightKg { get; }

    public ShipmentStatus Status { get; set; }

    public string Recipent { get; }

    public Parcel(string trackingNumber, decimal weightKg, ShipmentStatus status, string recipent)
    {
        TrackingNumber = trackingNumber;
        WeightKg = weightKg;
        Status = status;
        Recipent = recipent;
    }

    public Parcel(decimal weightKg, ShipmentStatus status, string recipent)
    {
        TrackingNumber = $"UA-{1000 + id++}";
        WeightKg = weightKg;
        Status = status;
        Recipent = recipent;
    }

    public override string? ToString() => $"{TrackingNumber}: {Status}, {WeightKg} kg";
}
