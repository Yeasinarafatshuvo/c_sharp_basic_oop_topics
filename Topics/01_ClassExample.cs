using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Class and Object
    // ==========================================

    /* 
     * EXPLANATION:
     * 
     * 1. Class: A blueprint or template for creating objects. It defines data (fields) and behavior (methods).
     *    Think of a class like a "Car Blueprint". You can't drive the blueprint.
     *    
     * 2. Object: An instance of a class. It is the actual entity created in memory based on the blueprint.
     *    Think of an object like the "Actual Car" built from the blueprint. You can drive it.
     */

    public static class ClassExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Class and Object Example   ");
            Console.WriteLine("------------------------------------------");

            // Creating an object of type 'Person'
            // 'person1' is the variable name (reference).
            // 'new Person()' allocates memory for the object.
            Person person1 = new Person();

            // Accessing public fields and methods using the dot (.) operator
            person1.Name = "Alice";
            person1.Age = 30;
            person1.Introduce();

            // Creating another distinct object from the same class
            Person person2 = new Person();
            person2.Name = "Bob";
            person2.Age = 25;
            person2.Introduce(); // Output varies because the data (state) is different for this object
        }
    }

    // Defining a simple class named 'Person'
    public class Person
    {
        // Fields (Data members) - these store the state of the object
        public string Name; 
        public int Age;

        // Method (Behavior) - this defines what the object can do
        public void Introduce()
        {
            Console.WriteLine($"Hi, I'm {Name} and I am {Age} years old.");
        }
    }
}
