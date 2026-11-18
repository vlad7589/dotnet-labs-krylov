namespace _03_generic_delegates_events;
internal class StatusChangedEventArgs<T> : EventArgs
{
    public T Item { get; }
    public ShipmentStatus OldStatus { get; }
    public ShipmentStatus NewStatus { get; }

    public StatusChangedEventArgs(T item, ShipmentStatus oldStatus, ShipmentStatus newStatus)
    {
        Item = item;
        OldStatus = oldStatus;
        NewStatus = newStatus;
    }
}
