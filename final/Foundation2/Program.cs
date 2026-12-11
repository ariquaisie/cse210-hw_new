using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("123 Main St", "Rexburg", "Idaho", "USA");
        Customer customer1 = new Customer("Aba", address1);
        List<Product> products1 = new List<Product>();
        products1.Add(new Product("Clothes", "C12", 10, 15));
        products1.Add(new Product("Shoes", "S34", 50, 6));
        products1.Add(new Product("Jewlries", "J56", 100, 2));
        Order order1 = new Order(products1, customer1);

        Address address2 = new Address("456 N Happy St", "Toronto", "Ontario", "Canada");
        Customer customer2 = new Customer("Jack", address2);
        List<Product> products2 = new List<Product>();
        products2.Add(new Product("Car", "C78", 70000, 1));
        products2.Add(new Product("House", "H90", 7000000, 2));
        Order order2 = new Order(products2, customer2);
        
        Console.WriteLine("ORDER 1");
        Console.WriteLine("----------------------");
        Console.WriteLine("Packing Label:");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine("Total Cost: $" + order1.CalculateTotalCost());
        
        Console.WriteLine("\nORDER 2");
        Console.WriteLine("----------------------");
        Console.WriteLine("Packing Label:");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine("Total Cost: $" + order2.CalculateTotalCost());
    }
}