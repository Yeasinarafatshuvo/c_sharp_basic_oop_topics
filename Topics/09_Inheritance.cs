using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Inheritance & Constructors
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. Inheritance: Allows a class (Derived) to inherit members from another class (Base).
     *    - Syntax: class Derived : Base
     *    - "is-a" relationship (e.g., Dog is an Animal).
     *    
     * 2. Constructor Inheritance:
     *    - Constructors are NOT inherited, but the base class constructor IS executed.
     *    - Use 'base(...)' to call a specific base constructor.
     */

    public static class InheritanceExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Inheritance Example        ");
            Console.WriteLine("------------------------------------------");

            Console.WriteLine("-- Creating Animal --");
            Animal a = new Animal();
            a.Eat();

            Console.WriteLine("\n-- Creating Dog --");
            // Dog inherits Eat() from Animal
            Dog d = new Dog();
            d.Eat(); 
            d.Bark();

            Console.WriteLine("\n-- Creating Puppy (Constructor Chaining) --");
            Puppy p = new Puppy("Spot");
        }
    }

    // Base Class (Parent)
    public class Animal
    {
        public Animal()
        {
            Console.WriteLine("Animal (Base) Constructor called");
        }

        public void Eat()
        {
            Console.WriteLine("Animal is eating...");
        }
    }

    // Derived Class (Child)
    public class Dog : Animal
    {
        public Dog()
        {
            // Implicitly calls base() which is Animal()
            Console.WriteLine("Dog (Derived) Constructor called");
        }

        public void Bark()
        {
            Console.WriteLine("Dog is barking...");
        }
    }

    public class Puppy : Dog
    {
        public string Name;

        // Calling base constructor explicitly
        public Puppy(string name) : base() 
        {
            Console.WriteLine($"Puppy {name} created.");
            Name = name;
        }
    }
}
