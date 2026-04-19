using System;

class Transaction
{
    public decimal Amount;
    public string Type;
    public DateTime Date;

    public Transaction(decimal amount, string type)
    {
        Amount = amount;
        Type = type;
        Date = DateTime.Now;
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"{Date} | {Type} | ${Amount}");
    }
}