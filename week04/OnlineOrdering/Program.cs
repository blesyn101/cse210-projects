using System;

class Program
{
    static void Main(string[] args)
    {
        // Order 1: Customer in the USA ($5 shipping)
        Address address1 = new Address("450 Serra Mall", "Stanford", "CA", "USA");
        Customer customer1 = new Customer("John David", address1);
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Wireless Mouse", "WM-101", 25.50, 2));
        order1.AddProduct(new Product("Mechanical Keyboard", "MK-204", 75.00, 1));
        order1.AddProduct(new Product("USB-C Cable", "UC-309", 9.99, 3));

        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order1.CalculateTotalCost():F2}\n");
        Console.WriteLine("----------------------------------------\n");

        // Order 2: Customer outside the USA ($35 shipping)
        Address address2 = new Address("10 Downing Street", "London", "Greater London", "United Kingdom");
        Customer customer2 = new Customer("Jane Smith", address2);
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Laptop Stand", "LS-402", 40.00, 1));
        order2.AddProduct(new Product("Webcam 1080p", "WC-510", 55.00, 2));

        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order2.CalculateTotalCost():F2}");
    }
}