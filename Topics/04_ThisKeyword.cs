using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: 'this' Keyword
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. 'this': A reference to the CURRENT instance of the class.
     * 
     * Uses:
     * A. To distinguish between class fields and method parameters when they have the same name.
     * B. To pass the current object as a parameter to another method.
     * C. To call another constructor from a constructor (Constructor Chaining).
     */

    public static class ThisKeywordExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: 'this' Keyword Example     ");
            Console.WriteLine("------------------------------------------");

            Student s1 = new Student("Tom", 101);
            s1.Display();

            // Constructor chaining will print multiple messages
            Student s2 = new Student("Jerru"); 
        }
    }

    public class Student
    {
        public string Name;
        public int Id;

        // Use A: Distinguishing fields from parameters
        public Student(string Name, int Id)
        {
            // 'Name' refers to the parameter
            // 'this.Name' refers to the class field
            this.Name = Name;
            this.Id = Id;
        }

        // Use C: Constructor Chaining
        // This calls the main constructor with a default ID of 0
        public Student(string Name) : this(Name, 0)
        {
            Console.WriteLine("-> Chained constructor called.");
        }

        public void Display()
        {
            // Optional to use 'this' here, but explicit
            Console.WriteLine($"Student: {this.Name}, ID: {this.Id}");
            
            // Use B: Passing current object
            Printer.PrintStudent(this);
        }
    }

    public class Printer
    {
        public static void PrintStudent(Student s)
        {
            Console.WriteLine($"Printing from external class: {s.Name}");
        }
    }
}
