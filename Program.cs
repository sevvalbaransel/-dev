
using System;
using System.Text;
using System.Globalization;
using System.Collections.Generic;

class Loan : IComparable<Loan>
{
    public string Title { get; set; }
    public string Member { get; set; }
    public DateTime LoanDate { get; set; }
    public DateTime DueDate { get; set; }

    public Loan(string title, string member, DateTime loanDate)
    {
        Title = title;
        Member = member;
        LoanDate = loanDate;
        DueDate = LoanDate.AddDays(14);
    }

    
    public int CompareTo(Loan other)
    {
        return DueDate.CompareTo(other.DueDate);
    }

    public string CreateReceipt(DateTime returnDate)
    {
        int lateDays = Math.Max(0, (returnDate - DueDate).Days);
        decimal lateFee = lateDays * 5;

        StringBuilder receipt = new StringBuilder();

        receipt.AppendLine("===== LIBRARY LOAN RECEIPT =====");
        receipt.AppendLine($"Member: {Member}");
        receipt.AppendLine($"Book: {Title}");
        receipt.AppendLine($"Loan Date: {LoanDate:dd.MM.yyyy}");
        receipt.AppendLine($"Due Date: {DueDate:dd.MM.yyyy}");
        receipt.AppendLine($"Return Date: {returnDate:dd.MM.yyyy}");
        receipt.AppendLine($"Late Days: {lateDays}");
        receipt.AppendLine($"Late Fee: {lateFee} TL");
        receipt.AppendLine("===============================");

        return receipt.ToString();
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("===== LIBRARY LOANS =====");

        
        Console.Write("Enter member name: ");
        string member = Console.ReadLine().Trim();

        Console.Write("Enter book title: ");
        string title = Console.ReadLine().Trim();

        
        Console.Write("Enter book code: ");
        string bookCode = Console.ReadLine().Trim();

        string[] parts = bookCode.Split('-');

        if (!bookCode.StartsWith("LIB-") || parts.Length != 3)
        {
            Console.WriteLine("Invalid book code!");
            return;
        }

        Console.WriteLine("Book code is valid.");

        
        Console.Write("Enter loan date (dd.MM.yyyy): ");
        string loanInput = Console.ReadLine();

        if (!DateTime.TryParseExact(
            loanInput,
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime loanDate))
        {
            Console.WriteLine("Invalid loan date!");
            return;
        }

        
        Loan loan = new Loan(title, member, loanDate);

       
        Console.Write("Enter return date (dd.MM.yyyy): ");
        string returnInput = Console.ReadLine();

        if (!DateTime.TryParseExact(
            returnInput,
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime returnDate))
        {
            Console.WriteLine("Invalid return date!");
            return;
        }

        
        Console.WriteLine();
        Console.WriteLine(loan.CreateReceipt(returnDate));

        
        List<Loan> loans = new List<Loan>();

        loans.Add(loan);
        loans.Sort();

        Console.WriteLine("Loans sorted by due date:");
        foreach (Loan item in loans)
        {
            Console.WriteLine($"{item.Title} - {item.DueDate:dd.MM.yyyy}");
        }
    }
}
