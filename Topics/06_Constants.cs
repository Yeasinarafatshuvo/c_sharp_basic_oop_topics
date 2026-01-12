using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Constants (const) and Readonly
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. const:
     *    - Value MUST be known at compile-time.
     *    - Cannot be changed ever.
     *    - Implicitly static (accessed via ClassName.ConstName).
     * 
     * 2. readonly:
     *    - Value can be assigned at runtime (e.g., in a constructor).
     *    - Cannot be changed after the constructor execution finishes.
     *    - Can be instance-level or static.
     */

    public static class ConstantsExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Constants Example          ");
            Console.WriteLine("------------------------------------------");

            // Accessing const
            // Note: We use MathConstants.Pi, not an instance variable.
            Console.WriteLine($"Value of PI (const): {MathConstants.Pi}");

            // Accessing readonly
            MathConstants mc = new MathConstants(42);
            mc.Display();

            MathConstants mc2 = new MathConstants(100);
            mc2.Display();
        }
    }

    public class MathConstants
    {
        // CONST: Must be initialized here.
        public const double Pi = 3.14159;

        // READONLY: Can be initialized here OR in constructors.
        public readonly int RuntimeValue;

        public MathConstants(int val)
        {
            // Allowed to assign to readonly in constructor
            RuntimeValue = val;
        }

        public void Display()
        {
            // Pi = 3.14; // ERROR: Can't change const
            // RuntimeValue = 5; // ERROR: Can't change readonly outside constructor
            Console.WriteLine($"Runtime Value (readonly): {RuntimeValue}");
        }
    }
}
