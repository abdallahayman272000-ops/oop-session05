using System;
using System.Collections.Generic;
using System.Text;

namespace oop_project
{
    public class DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return ($"the main Adress {City} {Street} {BuildingNumber}");
        }


    }
}
