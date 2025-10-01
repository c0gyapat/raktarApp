using ConsoleApp1.Models;
using ConsoleApp1.Repos;

string[] fileRows = [];

try
{
    fileRows = File.ReadAllLines("kutyakozmetika.csv");
}
catch (Exception ex)
{
    Console.WriteLine("Hiba a file beolvasásakor: " + ex.Message);
    return;
}

Console.WriteLine("Sikeres beolvasás! A fileban " + fileRows.Length + " sor van");

List<Customer> customers = new List<Customer>();

foreach (string row in fileRows.Skip(1))
{
    string[] rowSplit = row.Split(';');

    string customerName = rowSplit[0];
    string dogName = rowSplit[1];
    int dogAge = int.Parse(rowSplit[2]);
    string serviceName = rowSplit[3];
    int servicePriceHUF = int.Parse(rowSplit[4]);
    DateOnly appointmentDate = DateOnly.Parse(rowSplit[5]);
    int appointmentHour = int.Parse(rowSplit[6]);
    int appointmentMinute = int.Parse(rowSplit[7]);

    Customer customer = new Customer(customerName, dogName, dogAge, serviceName, servicePriceHUF, appointmentDate, appointmentHour, appointmentMinute);

    customers.Add(customer);
}

Customers customersRepo = new Customers(customers.ToArray());

Console.WriteLine("Különböző ügyfelek száma: " + customersRepo.CustomersArray.Select(c => c.CustomerName).Distinct().Count());

Console.WriteLine("\nKülönböző kutyák száma:" + customersRepo.CustomersArray.Select(c=> c.DogName).Distinct().Count());

Console.WriteLine("\nKülönböző kutyák nevei: " + string.Join(", ", customersRepo.CustomersArray.Select(c => c.DogName).Distinct()));

Console.WriteLine("\nKülönböző szolgáltatások nevei és árai:\n" + 
    string.Join("\n", customersRepo.CustomersArray
        .Select(c => c.ServiceName + " (" + c.ServicePriceHUF + " HUF)")
        .Distinct()
    )
);

DateOnly date = new DateOnly(2025, 10, 03);

Customer[] customersByDate = customersRepo.GetCustomersByDate(date);

Console.WriteLine("\n" + date.ToString() + " napon \n" + string.Join("\n", customersByDate.Select(c => c.CustomerName + " - " + c.ServiceName + " - " + new TimeOnly(c.AppointmentHour, c.AppointmentMinute))));