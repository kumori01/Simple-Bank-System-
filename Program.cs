using System;

class Program
{
    static void Main()
    {
       // Ask for account holder name
        Console.Write("Enter account holder name: ");
        string name = Console.ReadLine();
        
        if (string.IsNullOrEmpty(name))
        {
            name = "Guest";
        }
        
        // Create the account
        BankAccount myAccount = new BankAccount(name, 1000);
        
        Console.WriteLine($"\nAccount created for '{name}'!");
        Console.WriteLine($"Starting balance: $1000\n");
        
        // Menu loop
        bool running = true;
        
        while (running)
        {
            // Show menu
            Console.WriteLine($"\n--- {BankAccount.GetBankName()} ---");
            Console.WriteLine($"Welcome, {myAccount.AccountHolder}!");
            Console.WriteLine("1. Deposit Money");
            Console.WriteLine("2. Withdraw Money");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. View Statement");
            Console.WriteLine("5. Change Bank Name");
            Console.WriteLine("6. Exit");
            Console.Write("\nChoose an option: ");
            
            string choice = Console.ReadLine();
            Console.WriteLine();
            
            if (choice == "1")
            {
                // Deposit
                Console.Write("Amount to deposit: $");
                string depositInput = Console.ReadLine();
                decimal depositAmount;
                
                if (decimal.TryParse(depositInput, out depositAmount))
                {
                    myAccount.Deposit(depositAmount);
                }
                else
                {
                    Console.WriteLine("That's not a valid number!");
                }
            }
            else if (choice == "2")
            {
                // Withdraw
                Console.Write("Amount to withdraw: $");
                string withdrawInput = Console.ReadLine();
                decimal withdrawAmount;
                
                if (decimal.TryParse(withdrawInput, out withdrawAmount))
                {
                    myAccount.Withdraw(withdrawAmount);
                }
                else
                {
                    Console.WriteLine("That's not a valid number!");
                }
            }
            else if (choice == "3")
            {
                // Check balance
                Console.WriteLine($"Your current balance is: ${myAccount.GetBalance()}");
            }
            else if (choice == "4")
            {
                // View statement
                myAccount.ShowStatement();
            }
            else if (choice == "5")
            {
                // Change bank name
                Console.Write("Enter new bank name: ");
                string newBankName = Console.ReadLine();
                BankAccount.ChangeBankName(newBankName);
            }
            else if (choice == "6")
            {
                // Exit
                Console.WriteLine("Exiting...");
                running = false;
            }
            else
            {
                Console.WriteLine("Invalid choice! Pick 1-6.");
            }
        }
    }
}