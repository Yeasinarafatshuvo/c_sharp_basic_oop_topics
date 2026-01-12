using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Abstract Class
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. Abstract Class:
     *    - Cannot be instantiated directly.
     *    - Can contain abstract methods (no body) AND regular methods (with body).
     *    - Intended to be a base class.
     *    
     * 2. Abstract Method:
     *    - Only declaration, NO implementation.
     *    - Must be overridden in derived class (unless derived class is also abstract).
     */

    public static class AbstractClassExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Abstract Class Example     ");
            Console.WriteLine("------------------------------------------");

            // Shape s = new Shape(); // ERROR: Cannot create instance of abstract class

            Circle c = new Circle(5);
            c.DisplayInfo(); // Method from base
            Console.WriteLine($"Area of Circle: {c.CalculateArea()}"); // Overridden method

            Rectangle r = new Rectangle(4, 5);
            r.DisplayInfo();
            Console.WriteLine($"Area of Rectangle: {r.CalculateArea()}");
        }
    }

    // Abstract Base Class
    public abstract class Shape
    {
        // Abstract method - No body, must be implemented by children
        public abstract double CalculateArea();

        // Regular method - Has implementation, inherited by children
        public void DisplayInfo()
        {
            Console.WriteLine("I am a Shape.");
        }
    }

    public class Circle : Shape
    {
        public double Radius;

        public Circle(double radius)
        {
            Radius = radius;
        }

        // Must override abstract method useing 'override' keyword
        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    public class Rectangle : Shape
    {
        public double Width;
        public double Height;

        public Rectangle(double w, double h)
        {
            Width = w;
            Height = h;
        }

        public override double CalculateArea()
        {
            return Width * Height;
        }
    }
}
