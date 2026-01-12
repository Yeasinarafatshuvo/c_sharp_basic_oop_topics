using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Sealed Modifier
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. Sealed Class:
     *    - CANNOT be inherited from. 
     *    - Prevents derivation.
     *    - Useful for security or performance (compiler can optimize).
     * 
     * 2. Sealed Method:
     *    - Can only be used on a method that is already 'override'.
     *    - Prevents further overriding in derived classes.
     */

    public static class SealedModifierExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Sealed Modifier Example    ");
            Console.WriteLine("------------------------------------------");

            FinalClass fc = new FinalClass();
            fc.Display();

            // We cannot derive from FinalClass
            // class Sub : FinalClass { } // ERROR
        }
    }

    // Sealed Class
    public sealed class FinalClass
    {
        public void Display()
        {
            Console.WriteLine("FinalClass: I cannot be inherited.");
        }
    }

    public class ParentUtils
    {
        public virtual void Log()
        {
            Console.WriteLine("Parent: Log");
        }
    }

    public class ChildUtils : ParentUtils
    {
        // Sealed Method
        // We override the parent's Log, but we stop any further overriding.
        public sealed override void Log()
        {
            Console.WriteLine("Child: Log (Sealed)");
        }
    }

    public class GrandChildUtils : ChildUtils
    {
        // public override void Log() { } // ERROR: cannot override inherited member 'ChildUtils.Log' because it is sealed
    }
}
