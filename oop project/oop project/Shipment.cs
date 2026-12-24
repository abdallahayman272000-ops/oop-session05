namespace oop_project
{
    public abstract partial class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public static int TotalShipmentsCreated;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public Shipment()
        {
            trackingCode = "Unknown";
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
            TotalShipmentsCreated++;
        }

        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get { return trackingCode; }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value.Trim();
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public abstract decimal EstimatedCost { get; }

        public Shipment(string trackingcode)
        {
            if (!string.IsNullOrWhiteSpace(trackingcode))
                trackingCode = trackingcode;
            else
                trackingCode = "Unknown";

            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
            TotalShipmentsCreated++;
        }

        public Shipment(string trackcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination)
        {
            trackingCode = !string.IsNullOrWhiteSpace(trackcode) ? trackcode : "Unknown";
            this.description = !string.IsNullOrWhiteSpace(description) ? description.Trim() : "Unknown";
            this.weight = weight > 0 ? weight : 1;
            deliveryFee = deliveryfee > 0 ? deliveryfee : 50;
            Destination = destination ?? new DeliveryAddress("Unknown", "Unknown", 0);
            TotalShipmentsCreated++;
        }

        public void UpdateDeliveryFee(decimal newfee)
        {
            if (newfee > 0)
                DeliveryFee = newfee;
        }

        public abstract void PrintShipment();

        public decimal UpdateWeight(decimal newweight)
        {
            if (newweight > 0)
                Weight = newweight;

            return Weight;
        }

        public decimal UpdateWeight(decimal newweight, decimal packing)
        {
            if (newweight > 0 && packing > 0)
                Weight = newweight + packing;

            return Weight;
        }

        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        public Shipment ShallowCopy()
        {
            Shipment copiedShipment = (Shipment)MemberwiseClone();
            TotalShipmentsCreated++;
            return copiedShipment;
        }

        public Shipment DeepCopy()
        {
            Shipment copiedShipment = (Shipment)MemberwiseClone();
            if (Destination != null)
            {
                copiedShipment.Destination = new DeliveryAddress(
                    Destination.City,
                    Destination.Street,
                    Destination.BuildingNumber
                );
            }
            TotalShipmentsCreated++;
            return copiedShipment;
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
    }
}
