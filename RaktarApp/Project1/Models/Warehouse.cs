using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project1.Models
{
    internal class Warehouse
    {

        private readonly int _id;

        public string _name;

        public string _country;

        public string _region;

        public int _postCode;

        public string _city;

        public string _address;

        public List<WarehouseItem> _items = new List<WarehouseItem>();

        public Warehouse(int id, string name, Dictionary<string, string> address)
        {
            if (id < 0) {
                throw new ArgumentException("ID cannot be negative");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be empty");
            }


            if (!address.ContainsKey("address") || !address.ContainsKey("city") || !address.ContainsKey("postCode") || !address.ContainsKey("region") || !address.ContainsKey("country"))
            {
                throw new ArgumentException("Address must contain country, region, postCode, city, address");

            }

            _id = id;
            _name = name;
            _address = address["address"];
            _city = address["city"];
            _postCode = int.Parse(address["postCode"]);
            _region = address["region"];
            _country = address["country"];
        }


        public override string ToString()
        {
            return $"Warehouse ID: {_id}, Name: {_name}, Address: {_country} {_region} {_postCode} {_city} {_address}";
        }


    }
}
