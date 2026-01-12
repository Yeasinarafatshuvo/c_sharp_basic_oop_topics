using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Object Initializer
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. Object Initializer: A syntax that allows you to assign values to properties or fields 
     *    at the time of creation without invoking a specific constructor for those values.
     *    
     * 2. Syntax: Uses curly braces { } after the constructor call.
     *    
     * 3. Benefit: Makes code more readable and concise, especially when setting many properties.
     */

    public static class ObjectInitializerExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Object Initializer Example ");
            Console.WriteLine("------------------------------------------");

            // WITHOUT Object Initializer (Traditional way)
            Employee emp1 = new Employee();
            emp1.Id = 1;
            emp1.FirstName = "John";
            emp1.LastName = "Doe";
            Console.WriteLine("Employee 1 (Traditional): " + emp1.GetFullName());

            // WITH Object Initializer
            // Notice we set properties inside { }
            Employee emp2 = new Employee
            {
                Id = 2,
                FirstName = "Jane",
                LastName = "Smith"
            };
            Console.WriteLine("Employee 2 (Initializer): " + emp2.GetFullName());

            // You can also mix constructors and initializers
            // Hypothetically if there was a constructor taking ID: new Employee(3) { FirstName = "..." }
        }
    }

    public class Employee
    {
        public int Id;
        public string FirstName;
        public string LastName;

        public string GetFullName()
        {
            return $"{FirstName} {LastName} (ID: {Id})";
        }
    }
}
