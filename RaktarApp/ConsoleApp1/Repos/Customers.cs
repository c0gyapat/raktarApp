using ConsoleApp1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Repos
{
    internal class Customers
    {
        Customer[] _customers;

        public Customers(Customer[] customers)
        {
            _customers = customers;
        }

        public Customer[] CustomersArray => _customers;


        public Customer[] GetCustomersByDate(DateOnly date)
        {
            return _customers.Where(c => c.AppointmentDate == date).Distinct().ToArray();
        }
    }
}
