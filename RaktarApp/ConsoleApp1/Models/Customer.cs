using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    internal class Customer
    {
        string _customerName;
        string _dogName;
        int _dogAge;
        string _serviceName;
        int _servicePriceHUF;
        DateOnly _appointmentDate;
        int _appointmentHour;
        int _appointmentMinute;

        public Customer(string customerName, string dogName, int dogAge, string serviceName, int servicePriceHUF, DateOnly appointmentDate, int appointmentHour, int appointmentMinute)
        {
            _customerName = customerName;
            _dogName = dogName;
            _dogAge = dogAge;
            _serviceName = serviceName;
            _servicePriceHUF = servicePriceHUF;
            _appointmentDate = appointmentDate;
            _appointmentHour = appointmentHour;
            _appointmentMinute = appointmentMinute;
        }

        public string CustomerName => _customerName;    
        public string DogName => _dogName;
        public int DogAge => _dogAge;
        public string ServiceName => _serviceName;

        public int ServicePriceHUF => _servicePriceHUF;

        public DateOnly AppointmentDate {
            get => _appointmentDate;
            set => _appointmentDate = value;
        }

        public int AppointmentHour {
            get => _appointmentHour;
            set => _appointmentHour = value;
        }

        public int AppointmentMinute {
            get => _appointmentMinute;
            set => _appointmentMinute = value;
        }

        public override string ToString()
        {
            return $"{CustomerName} - {DogName} ({DogAge} years) - {ServiceName} for {ServicePriceHUF} HUF on {AppointmentDate} at {AppointmentHour}:{AppointmentMinute:D2}";
        }
    }
}
