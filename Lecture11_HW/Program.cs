using System;
using System.Collections.Generic;
using System.Globalization;

class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string message) : base(message)
    {
    }
}

class Transaction
{
    public string Type { get; }
    public decimal Amount { get; }
    public DateTime Date { get; }

    public Transaction(string type, decimal amount)
    {
        Type = type;
        Amount = amount;
        Date = DateTime.Now;
    }
}

class Account
{
    private readonly List<Transaction> transactions = new List<Transaction>();

    public string Owner { get; }
    public decimal Balance { get; private set; }
    public DateTime OpenedOn { get; }

    public Account(string owner)
    {
        Owner = owner;
        Balance = 0m;
        OpenedOn = DateTime.Now;
    }

    public void Deposit(decimal amount)
    {
        ValidateAmount(amount);

        decimal newBalance = Balance + amount;
        transactions.Add(new Transaction("Deposit", amount));
        Balance = newBalance;
    }

    public void Withdraw(decimal amount)
    {
        ValidateAmount(amount);

        if (amount > Balance)
        {
            throw new InsufficientBalanceException($"Insufficient balance. Available: {Balance} TL.");
        }

        transactions.Add(new Transaction("Withdraw", amount));
        Balance -= amount;
    }

    public void PrintStatement()
    {
        TimeSpan timeOpen = DateTime.Now - OpenedOn;

        Console.WriteLine("\n--- Account Statement ---");
        Console.WriteLine($"Owner: {Owner}");
        Console.WriteLine($"Opened on: {OpenedOn:dd.MM.yyyy HH:mm}");
        Console.WriteLine($"Days open: {timeOpen.Days}");

        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions yet.");
        }

        foreach (Transaction transaction in transactions)
        {
            Console.WriteLine($"{transaction.Date:dd.MM.yyyy HH:mm} | {transaction.Type} | {transaction.Amount} TL");
        }

        Console.WriteLine($"Balance: {Balance} TL");
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }
    }
}

class Program
{
    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
        Console.WriteLine("Safe Bank Account");

        string? owner;
        while (true)
        {
            Console.Write("Account owner: ");
            owner = Console.ReadLine();

            if (owner == null)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(owner))
            {
                break;
            }

            Console.WriteLine("Please enter a name.");
        }

        Account account = new Account(owner.Trim());

        while (true)
        {
            Console.WriteLine("\n1 Deposit | 2 Withdraw | 3 Statement | 0 Exit");
            Console.Write("Choice: ");
            string? choice = Console.ReadLine();

            switch (choice?.Trim())
            {
                case "1":
                    ProcessTransaction(account, deposit: true);
                    break;
                case "2":
                    ProcessTransaction(account, deposit: false);
                    break;
                case "3":
                    account.PrintStatement();
                    break;
                case "0":
                case null:
                    return;
                default:
                    Console.WriteLine("Invalid choice. Enter 1, 2, 3 or 0.");
                    break;
            }
        }
    }

    private static void ProcessTransaction(Account account, bool deposit)
    {
        try
        {
            Console.Write("Amount (e.g. 100,50): ");
            string? input = Console.ReadLine();

            if (input == null)
            {
                return;
            }

            NumberStyles amountStyle = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            if (!decimal.TryParse(input.Trim(), amountStyle, CultureInfo.CurrentCulture, out decimal amount))
            {
                Console.WriteLine("Invalid amount. Use digits and a comma for decimals.");
                return;
            }

            if (deposit)
            {
                account.Deposit(amount);
                Console.WriteLine("Deposit successful.");
            }
            else
            {
                account.Withdraw(amount);
                Console.WriteLine("Withdrawal successful.");
            }

            Console.WriteLine($"Current balance: {account.Balance} TL");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (InsufficientBalanceException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (OverflowException)
        {
            Console.WriteLine("The resulting balance is too large.");
        }
        finally
        {
            Console.WriteLine("Transaction finished");
        }
    }
}