namespace _03_generic_delegates_events;
internal class Tracker<T> where T : class, IShipment
{
    private readonly List<T> _items = new();

    private Func<T, decimal>? _tariff;

    public event EventHandler<StatusChangedEventArgs<T>>? StatusChanged;

    public void Add(T item) => _items.Add(item);
    
    public bool AdvanceStatus(string trackingNumber)
    { 
        T? item = _items.FirstOrDefault(i => i.TrackingNumber == trackingNumber);
        if (item != null && item.Status != ShipmentStatus.Recieved)
        {
            ShipmentStatus oldStatus = item.Status;
            ShipmentStatus newStatus = (ShipmentStatus)((int)oldStatus + 1);

            item.Status = newStatus;

            OnStatusChanged(
                new StatusChangedEventArgs<T>(item, oldStatus, newStatus)
            );

            return true;
        }

        return false;
    }
    public decimal GetCost(T item) => _tariff?.Invoke(item) ?? item.WeightKg * 40;
    public void ForEach(Action<T> action) => _items.ForEach(action);
    public void SetTariff(Func<T, decimal>? tariff) => _tariff = tariff;
    public void ShowItem(T item) => Console.WriteLine($"{item}, {GetCost(item)} uah");
    protected virtual void OnStatusChanged(StatusChangedEventArgs<T> e) => StatusChanged?.Invoke(this, e);
}
