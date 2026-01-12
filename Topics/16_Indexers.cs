using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Indexers
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. Indexer: Allows an object to be indexed just like an array.
     *    - Syntax: public ReturnType this[int index] { get; set; }
     *    - Useful for classes that represent a collection of items.
     *    - Can be overloaded (e.g., index by string instead of int).
     */

    public static class IndexersExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Indexers Example           ");
            Console.WriteLine("------------------------------------------");

            StringCollection collection = new StringCollection();

            // Using Indexer to SET values
            collection[0] = "Item 1";
            collection[1] = "Item 2";
            collection[9] = "Item 10"; // Inside bounds

            // Using Indexer to GET values
            Console.WriteLine($"Element at 0: {collection[0]}");
            Console.WriteLine($"Element at 1: {collection[1]}");

            // collection[100] = "Error"; // Throws exception (handled in class)
        }
    }

    public class StringCollection
    {
        private string[] _data = new string[10];

        // INDEXER DEFINITION
        public string this[int index]
        {
            get
            {
                if (index < 0 || index >= _data.Length)
                {
                    return "Index Out of Range";
                }
                return _data[index];
            }
            set
            {
                if (index >= 0 && index < _data.Length)
                {
                    _data[index] = value;
                }
                else
                {
                    Console.WriteLine($"Error: Index {index} is out of range.");
                }
            }
        }
    }
}
