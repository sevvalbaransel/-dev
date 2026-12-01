
using System;

interface IPayable
{
    decimal Amount { get; }
    void Pay();
}

abstract class Payment : IPayable, IComparable<Payment>
{
    public decimal Amount { get; }
    public static decimal TotalPaid { get; private set; } = 0;

    public Payment(decimal amount)
    {
        Amount = amount;
    }

    public abstract void Pay();

    protected void AddToTotal()
    {
        TotalPaid += Amount;
    }

    public int CompareTo(Payment other)
    {
        return Amount.CompareTo(other.Amount);
    }
}

class CreditCard : Payment
{
    public CreditCard(decimal amount) : base(amount) { }

    public override void Pay()
    {
        Console.WriteLine($"Credit Card Payment: {Amount} TL");
        AddToTotal();
    }
}

class Cash : Payment
{
    public Cash(decimal amount) : base(amount) { }

    public override void Pay()
    {
        Console.WriteLine($"Cash Payment: {Amount} TL");
        AddToTotal();
    }
}

class MobileWallet : Payment
{
    public MobileWallet(decimal amount) : base(amount) { }

    public override void Pay()
    {
        Console.WriteLine($"Mobile Wallet Payment: {Amount} TL");
        AddToTotal();
    }
}

class Program
{
    static void Main()
    {
        Payment[] payments =
        {
            new CreditCard(500),
            new Cash(200),
            new MobileWallet(350),
            new CreditCard(150)
        };

        Array.Sort(payments);

        Console.WriteLine("Payment List (Sorted):");
        Console.WriteLine();

        foreach (Payment p in payments)
        {
            p.Pay();
        }

        Console.WriteLine();
        Console.WriteLine($"Total Paid: {Payment.TotalPaid} TL");
    }
}

