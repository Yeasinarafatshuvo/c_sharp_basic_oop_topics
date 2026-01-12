using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Constructors
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. Constructor: A special method that is called automatically when an object is created (instantiated).
     * 2. Purpose: Primarily used to initialize the data members of the new object.
     * 3. Name: Must have the SAME name as the class.
     * 4. Return Type: Does NOT have a return type (not even void).
     * 5. Overloading: You can have multiple constructors with different parameters.
     */

    public static class ConstructorExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Constructor Example        ");
            Console.WriteLine("------------------------------------------");

            // Using the Default Constructor
            Product p1 = new Product();
            p1.DisplayDetails();

            // Using the Parameterized Constructor
            Product p2 = new Product("Laptop", 1200.50);
            p2.DisplayDetails();

            // Using another Overloaded Constructor
            Product p3 = new Product("Mouse");
            p3.DisplayDetails();
        }
    }

    public class Product
    {
        public string Name;
        public double Price;

        // 1. Default Constructor (Parameterless)
        // If you don't define ANY constructor, C# provides a default one automatically.
        // But if you define one, the automatic one is removed, so we often explicitly add it back.
        public Product()
        {
            Console.WriteLine("-> Default constructor called.");
            Name = "Unknown";
            Price = 0.0;
        }

        // 2. Parameterized Constructor
        // Allows you to set values at the time of creation.
        public Product(string name, double price)
        {
            Console.WriteLine($"-> Parameterized constructor called for {name}.");
            Name = name;
            Price = price;
        }

        // 3. Constructor Overloading
        // Same name, different parameter list.
        public Product(string name)
        {
            Console.WriteLine($"-> Single-parameter constructor called for {name}.");
            Name = name;
            Price = 10.0; // Default price if not provided
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"[Product Info] Name: {Name}, Price: ${Price}");
        }
    }
}
