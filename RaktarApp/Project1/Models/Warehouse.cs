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

        public Warehouse(int id, string name)
        {
            _id = id;
            _name = name;
        }

    }
}
