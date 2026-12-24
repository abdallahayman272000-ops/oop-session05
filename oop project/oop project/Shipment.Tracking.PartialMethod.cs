namespace oop_project
{
    public abstract partial class Shipment
    {
        private partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
