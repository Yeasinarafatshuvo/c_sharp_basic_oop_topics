using System;
using CSharpBasicOOP.Topics;

namespace CSharpBasicOOP
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                PrintHelp();
                return;
            }

            string topic = args[0].ToLower();

            Console.WriteLine($"\n[OOP Runner] Requested Topic: {args[0]}\n");

            switch (topic)
            {
                // Basic
                case "class":
                    ClassExample.Run();
                    break;
                case "constructor":
                    ConstructorExample.Run();
                    break;
                case "objectinitializer":
                    ObjectInitializerExample.Run();
                    break;
                case "this":
                    ThisKeywordExample.Run();
                    break;
                case "properties":
                    PropertiesExample.Run();
                    break;
                case "constants":
                    ConstantsExample.Run();
                    break;
                case "accessmodifiers":
                    AccessModifiersExample.Run();
                    break;
                
                // Static
                case "static":
                    StaticExamples.Run();
                    break;

                // Inheritance & Polymorphism
                case "inheritance":
                    InheritanceExample.Run();
                    break;
                case "abstract":
                    AbstractClassExample.Run();
                    break;
                case "virtual":
                case "override":
                    VirtualOverrideExample.Run();
                    break;
                case "sealed":
                    SealedModifierExample.Run();
                    break;
                case "new":
                    NewModifierExample.Run();
                    break;
                case "casting":
                    CastingExample.Run();
                    break;

                // Interfaces
                case "interfaces":
                    InterfacesExample.Run();
                    break;

                // Advanced
                case "indexer":
                    IndexersExample.Run();
                    break;
                case "anonymous":
                    AnonymousTypesExample.Run();
                    break;

                default:
                    Console.WriteLine($"Error: Topic '{topic}' not found.");
                    PrintHelp();
                    break;
            }

            Console.WriteLine("\n[OOP Runner] Execution Finished.\n");
        }

        static void PrintHelp()
        {
            Console.WriteLine("Usage: dotnet run [TopicName]");
            Console.WriteLine("\nAvailable Topics:");
            Console.WriteLine(" - Class");
            Console.WriteLine(" - Constructor");
            Console.WriteLine(" - ObjectInitializer");
            Console.WriteLine(" - This");
            Console.WriteLine(" - Properties");
            Console.WriteLine(" - Constants");
            Console.WriteLine(" - AccessModifiers");
            Console.WriteLine(" - Static");
            Console.WriteLine(" - Inheritance");
            Console.WriteLine(" - Abstract");
            Console.WriteLine(" - Virtual (or Override)");
            Console.WriteLine(" - Sealed");
            Console.WriteLine(" - New");
            Console.WriteLine(" - Casting");
            Console.WriteLine(" - Interfaces");
            Console.WriteLine(" - Indexer");
            Console.WriteLine(" - Anonymous");
        }
    }
}
