using System;

namespace CSharpBasicOOP.Topics
{
    // ==========================================
    // Topic: Properties
    // ==========================================

    /*
     * EXPLANATION:
     * 
     * 1. Property: A member that provides a flexible mechanism to read, write, or compute the value of a private field.
     * 
     * Types:
     * A. Comparison with Public Field (Bad Practice usually)
     * B. Full Property (with backing field and logic)
     * C. Auto-Implemented Property (Concise)
     * D. Read-Only Property (Get only)
     * E. Init-Only Property (Set only during initialization)
     */

    public static class PropertiesExample
    {
        public static void Run()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("       Runing: Properties Example         ");
            Console.WriteLine("------------------------------------------");

            BankAccount account = new BankAccount();

            // Using Full Property
            account.Balance = 100; // Calls the 'set' block
            // account.Balance = -50; // Would trigger the validation logic in 'set'
            Console.WriteLine($"Balance: {account.Balance}"); // Calls the 'get' block

            // Using Auto-Implemented Property
            account.AccountName = "Savings";
            Console.WriteLine($"Account Name: {account.AccountName}");

            // Read-Only
            Console.WriteLine($"Created Date: {account.CreatedDate}");
            // account.CreatedDate = DateTime.Now; // Error: Property is read-only

            // Init-Only
            BankAccount account2 = new BankAccount { AccountId = 555 };
            Console.WriteLine($"Account ID: {account2.AccountId}");
            // account2.AccountId = 666; // Error: Init-only property can only be assigned in object initializer
        }
    }

    public class BankAccount
    {
        // 1. Full Property (Encapsulation)
        private decimal _balance; // Backing field

        public decimal Balance
        {
            get 
            { 
                return _balance; 
            }
            set 
            {
                // Validation logic
                if (value >= 0)
                {
                    _balance = value;
                }
                else
                {
                    Console.WriteLine("Error: Balance cannot be negative.");
                }
            }
        }

        // 2. Auto-Implemented Property
        // Compiler creates a hidden backing field automatically.
        public string AccountName { get; set; }

        // 3. Read-Only Property
        public DateTime CreatedDate { get; } = DateTime.Now;

        // 4. Init-Only Property (C# 9.0+)
        // Can only be set in constructor or object initializer.
        public int AccountId { get; init; }
    }
}
