namespace oop_project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle();

            Console.Write("Enter Center Name: ");
            string centerName = Console.ReadLine() ?? "Default Center";
            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("\nEnter Standard Shipment Data");
            Console.Write("Tracking Code: ");
            string trackingCode1 = Console.ReadLine() ?? "SH001";
            Console.Write("Description: ");
            string description1 = Console.ReadLine() ?? "Standard shipment";
            Console.Write("Weight: ");
            decimal weight1 = decimal.Parse(Console.ReadLine() ?? "1");
            Console.Write("Delivery Fee: ");
            decimal deliveryFee1 = decimal.Parse(Console.ReadLine() ?? "50");
            Console.Write("City: ");
            string city1 = Console.ReadLine() ?? "Cairo";
            Console.Write("Street: ");
            string street1 = Console.ReadLine() ?? "Main Street";
            Console.Write("Building Number: ");
            int buildingNumber1 = int.Parse(Console.ReadLine() ?? "1");
            DeliveryAddress address1 = new DeliveryAddress(city1, street1, buildingNumber1);
            StandardShipment standard = new StandardShipment(trackingCode1, description1, weight1, deliveryFee1, address1);

            Console.WriteLine("\nEnter Express Shipment Data");
            Console.Write("Tracking Code: ");
            string trackingCode2 = Console.ReadLine() ?? "SH002";
            Console.Write("Description: ");
            string description2 = Console.ReadLine() ?? "Express shipment";
            Console.Write("Weight: ");
            decimal weight2 = decimal.Parse(Console.ReadLine() ?? "1");
            Console.Write("Delivery Fee: ");
            decimal deliveryFee2 = decimal.Parse(Console.ReadLine() ?? "50");
            Console.Write("City: ");
            string city2 = Console.ReadLine() ?? "Cairo";
            Console.Write("Street: ");
            string street2 = Console.ReadLine() ?? "Main Street";
            Console.Write("Building Number: ");
            int buildingNumber2 = int.Parse(Console.ReadLine() ?? "1");
            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine() ?? "0");
            DeliveryAddress address2 = new DeliveryAddress(city2, street2, buildingNumber2);
            ExpressShipment express = new ExpressShipment(trackingCode2, description2, weight2, deliveryFee2, address2, extraFee);

            Console.WriteLine("\nEnter International Shipment Data");
            Console.Write("Tracking Code: ");
            string trackingCode3 = Console.ReadLine() ?? "SH003";
            Console.Write("Description: ");
            string description3 = Console.ReadLine() ?? "International shipment";
            Console.Write("Weight: ");
            decimal weight3 = decimal.Parse(Console.ReadLine() ?? "1");
            Console.Write("Delivery Fee: ");
            decimal deliveryFee3 = decimal.Parse(Console.ReadLine() ?? "50");
            Console.Write("City: ");
            string city3 = Console.ReadLine() ?? "Cairo";
            Console.Write("Street: ");
            string street3 = Console.ReadLine() ?? "Main Street";
            Console.Write("Building Number: ");
            int buildingNumber3 = int.Parse(Console.ReadLine() ?? "1");
            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine() ?? "Unknown";
            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine() ?? "0");
            DeliveryAddress address3 = new DeliveryAddress(city3, street3, buildingNumber3);
            InternationalShipment international = new InternationalShipment(trackingCode3, description3, weight3, deliveryFee3, address3, destinationCountry, customsFee);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            center.PrintAllShipments();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Total Shipments Created: " + Shipment.GetTotalShipmentsCreated());

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment 04 - Tracking and Insurance");
            center.PrintTrackingStatuses();
            DeliveryReport report = new DeliveryReport();
            report.PrintInsurance(standard);
            report.PrintInsurance(express);
            report.PrintInsurance(international);

            ITrackable[] trackableShipments = { standard, express, international };
            foreach (ITrackable shipment in trackableShipments)
                report.PrintShipment(shipment);

            IInsurable[] insurableShipments = { standard, express, international };
            foreach (IInsurable shipment in insurableShipments)
                report.PrintInsurance(shipment);

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            Shipment assignedShipment = standard;
            Console.WriteLine($"Original Shipment: {standard.TrackingCode}");
            Console.WriteLine($"Assigned Shipment: {assignedShipment.TrackingCode}");
            Console.WriteLine($"Same Object: {ReferenceEquals(standard, assignedShipment)}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Shallow Copy");
            Shipment shallowCopy = standard.ShallowCopy();
            Console.WriteLine($"Original Address: {standard.Destination.City}");
            Console.WriteLine($"Copied Address: {shallowCopy.Destination.City}");
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Address After Change: {standard.Destination.City}");
            Console.WriteLine($"Copied Address After Change: {shallowCopy.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(standard.Destination, shallowCopy.Destination)}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Deep Copy");
            standard.Destination.City = city1;
            Shipment deepCopy = standard.DeepCopy();
            Console.WriteLine($"Original Address: {standard.Destination.City}");
            Console.WriteLine($"Copied Address: {deepCopy.Destination.City}");
            deepCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Address After Change: {standard.Destination.City}");
            Console.WriteLine($"Copied Address After Change: {deepCopy.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(standard.Destination, deepCopy.Destination)}");

            Shipment copiedShipment = standard.CopyShipment();
            Console.WriteLine($"CopyShipment Result: {copiedShipment.TrackingCode}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine($"{standard.TrackingCode} Is Delivered: {standard.IsDelivered()}");
            Console.WriteLine($"{international.TrackingCode} Is Delivered: {international.IsDelivered()}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            express.UpdateTrackingStatus("Delivered");

            Console.WriteLine("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";
            Shipment searchedShipment = center[searchCode];
            if (searchedShipment != null)
                searchedShipment.PrintShipment();
            else
                Console.WriteLine("Shipment not found.");

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";
            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment removed successfully.");
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine("\nRemaining Shipments:");
            center.PrintAllShipments();

            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");
            center.Driver = driver;
            Console.WriteLine("Driver Information:");
            Console.WriteLine($"ID: {center.Driver.DriverId}");
            Console.WriteLine($"Name: {center.Driver.FullName}");
            Console.WriteLine($"Phone: {center.Driver.PhoneNumber}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();
        }
    }
}
