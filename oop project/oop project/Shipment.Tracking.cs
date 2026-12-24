namespace oop_project
{
    public abstract partial class Shipment
    {
        private string trackingStatus = "In Transit";

        public string GetTrackingStatus()
        {
            return trackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            trackingStatus = newStatus.Trim();
            OnTrackingStatusChanged(trackingStatus);
        }

        private partial void OnTrackingStatusChanged(string newStatus);
    }
}
