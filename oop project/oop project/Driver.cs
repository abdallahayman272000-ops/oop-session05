
namespace oop_project
{
    public class Driver
    {
        private int driverId;
        private string fullName;
        private string phoneNumber;

        public int DriverId
        {
            get { return driverId; }
            set
            {
                if (value > 0)
                    driverId = value;
            }
        }

        public string FullName
        {
            get { return fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    fullName = value.Trim();
            }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    phoneNumber = value.Trim();
            }
        }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
}
