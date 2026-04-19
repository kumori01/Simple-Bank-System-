using System;
using System.Collections.Generic;

class BankAccount
{
    // Shared bank name for all accounts
    private static string bankName = "Nile National Bank";
    
    // Stuff each account has
    public string AccountHolder;
    private decimal balance;
    private List<Transaction> transactions = new List<Transaction>();
    
    // Constructor, runs when you make a new account
    public BankAccount(string accountHolder, decimal initialBalance)
    {
        AccountHolder = accountHolder;
        
        if (initialBalance < 0)
        {
            Console.WriteLine("Initial balance can't be negative! Setting to 0.");
            balance = 0;
        }
        else
        {
            balance = initialBalance;
        }
    }
    
    // Deposit money
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Can't deposit zero or negative money!");
            return;
        }
        
        balance = balance + amount;
        Transaction newTransaction = new Transaction(amount, "Deposit");
        transactions.Add(newTransaction);
        Console.WriteLine($"Deposited ${amount}. New balance: ${balance}");
    }
    
    // Withdraw money
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Can't withdraw zero or negative money!");
            return;
        }
        
        if (amount > balance)
        {
            Console.WriteLine($"Can't withdraw ${amount}. You only have ${balance}!");
            return;
        }
        
        balance = balance - amount;
        Transaction newTransaction = new Transaction(amount, "Withdrawal");
        transactions.Add(newTransaction);
        Console.WriteLine($"Withdrew ${amount}. New balance: ${balance}");
    }
    
    // Check balance
    public decimal GetBalance()
    {
        return balance;
    }
    
    // Change bank name for all users
    public static void ChangeBankName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {
            Console.WriteLine("Bank name can't be empty!");
            return;
        }
        bankName = newName;
        Console.WriteLine($"Bank name changed to: {bankName}");
    }
    
    // Get bank name
    public static string GetBankName()
    {
        return bankName;
    }
    
    // Show all transactions
    public void ShowStatement()
    {
        Console.WriteLine($"\n{bankName}");
        Console.WriteLine($"Account Holder: {AccountHolder}");
        Console.WriteLine($"Current Balance: ${balance}");
        Console.WriteLine("\nTransaction History:");
        
        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions yet.");
        }
        else
        {
            foreach (Transaction t in transactions)
            {
                t.DisplayDetails();
            }
        }
        Console.WriteLine();
    }
}