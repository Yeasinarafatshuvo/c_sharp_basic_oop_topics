using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Access Modifiers
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. Public: Accessible from anywhere.
     * 2. Private: Accessible ONLY within the containing class (default for class members).
     * 3. Protected: Accessible within the containing class AND derived classes.
     * 4. Internal: Accessible anywhere within the SAME assembly (project).
     * 5. Protected Internal: Accessible in same assembly OR derived classes in other assemblies.
     * 6. Private Protected: Accessible in same assembly AND derived classes (C# 7.2+).
     */

    public static class AccessModifiersExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Access Modifiers Example   ");
            Console.WriteLine("------------------------------------------");

            SecureClass sc = new SecureClass();
            
            // Public is accessible
            Console.WriteLine($"Public Info: {sc.PublicInfo}");

            // Internal is accessible (since we are in the same project)
            Console.WriteLine($"Internal Info: {sc.InternalInfo}");

            // sc.PrivateInfo;   // ERROR: Private not accessible
            // sc.ProtectedInfo; // ERROR: Protected not accessible here (not a subclass)

            Console.WriteLine("Access Modifier checks complete.");
        }
    }

    public class SecureClass
    {
        public string PublicInfo = "I am Public";
        private string PrivateInfo = "I am Private";
        protected string ProtectedInfo = "I am Protected";
        internal string InternalInfo = "I am Internal";

        public void ShowAll()
        {
            // Inside the class, we can access EVERYTHING
            Console.WriteLine(PublicInfo);
            Console.WriteLine(PrivateInfo);
            Console.WriteLine(ProtectedInfo);
            Console.WriteLine(InternalInfo);
        }
    }

    // Example of inheritance accessing protected members
    public class ChildClass : SecureClass
    {
        public void AccessAttributes()
        {
            Console.WriteLine("Accessing from Child Class:");
            Console.WriteLine(PublicInfo);     // Accessible
            // Console.WriteLine(PrivateInfo); // Error
            Console.WriteLine(ProtectedInfo);  // Accessible (Protected)
            Console.WriteLine(InternalInfo);   // Accessible (Internal)
        }
    }
}
