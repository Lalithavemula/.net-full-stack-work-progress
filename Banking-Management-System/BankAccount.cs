using System;
using System.Collections.Generic;

class Transaction
{
    public int transactionId;
    public string transactionType;
    public decimal amount;
    public DateTime transactionDate;
    public decimal remainingBalance;

    public Transaction(int id, string type, decimal amount, decimal balance)
    {
        transactionId = id;
        transactionType = type;
        this.amount = amount;
        remainingBalance = balance;
        transactionDate = DateTime.Now;
    }

    public void DisplayTransaction()
    {
        Console.WriteLine("\nTransaction ID      : " + transactionId);
        Console.WriteLine("Transaction Type    : " + transactionType);
        Console.WriteLine("Amount              : Rs. " + amount);
        Console.WriteLine("Date and Time       : " + transactionDate);
        Console.WriteLine("Remaining Balance   : Rs. " + remainingBalance);
    }
}

class BankAccount
{
    // Instance variables
    public long accountNumber;
    public string accountHolderName = "";
    public decimal balance;
    public string accountType = "";
    public int age;
    public char gender;
    public bool isActive;

    // PIN and lock status
    private string accountPIN = "";
    private bool isLocked = false;

    // Static variables
    public static string bankName = "ABC Bank";
    public static int totalAccounts = 0;
    public static int totalTransactions = 0;

    private static int nextTransactionId = 1;

    // Constant fields
    public const decimal MINIMUM_BALANCE = 500;
    public const decimal MAXIMUM_WITHDRAWAL = 25000;

    // Readonly field
    public readonly DateTime accountCreatedDate;

    // Transaction list
    public List<Transaction> transactions = new List<Transaction>();

    public BankAccount()
    {
        accountCreatedDate = DateTime.Now;
    }

    // Create account
    public void CreateAccount()
    {
        Console.Write("\nEnter Account Number (10 digits): ");

        if (!long.TryParse(Console.ReadLine(), out accountNumber) ||
            !ValidateAccountNumber(accountNumber))
        {
            Console.WriteLine("Invalid Account Number!");
            return;
        }

        Console.Write("Enter Account Holder Name: ");
        accountHolderName = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(accountHolderName))
        {
            Console.WriteLine("Name cannot be empty!");
            return;
        }

        Console.Write("Enter Age: ");

        if (!int.TryParse(Console.ReadLine(), out age) || age <= 0)
        {
            Console.WriteLine("Invalid Age!");
            return;
        }

        Console.Write("Enter Gender (M/F): ");

        if (!char.TryParse(Console.ReadLine(), out gender))
        {
            Console.WriteLine("Invalid Gender!");
            return;
        }

        Console.WriteLine("\nSelect Account Type:");
        Console.WriteLine("1. Savings Account");
        Console.WriteLine("2. Current Account");
        Console.WriteLine("3. Salary Account");

        Console.Write("Enter your choice: ");

        if (!int.TryParse(Console.ReadLine(), out int typeChoice))
        {
            Console.WriteLine("Invalid Account Type!");
            return;
        }

        switch (typeChoice)
        {
            case 1:
                accountType = "Savings";
                break;

            case 2:
                accountType = "Current";
                break;

            case 3:
                accountType = "Salary";
                break;

            default:
                Console.WriteLine("Invalid Account Type!");
                return;
        }

        Console.Write("Create a 4-digit PIN: ");
        string pin = Console.ReadLine() ?? "";

        if (pin.Length != 4 || !int.TryParse(pin, out _))
        {
            Console.WriteLine("Please enter a valid 4-digit PIN!");
            return;
        }

        accountPIN = pin;

        Console.Write("Enter Opening Deposit (minimum Rs. 500): ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal amount) ||
            amount < MINIMUM_BALANCE)
        {
            Console.WriteLine("Opening deposit must be at least Rs. 500!");
            return;
        }

        balance = amount;
        isActive = true;
        totalAccounts++;

        AddTransaction("Opening Deposit", amount);

        Console.WriteLine("\nAccount Created Successfully!");
    }

    // PIN verification
    public bool VerifyPIN()
    {
        if (isLocked)
        {
            Console.WriteLine("Account Temporarily Locked!");
            return false;
        }

        int attempts = 0;

        while (attempts < 3)
        {
            Console.Write("Enter your PIN: ");
            string enteredPIN = Console.ReadLine() ?? "";

            if (enteredPIN == accountPIN)
            {
                Console.WriteLine("PIN Verified Successfully!");
                break;
            }
            else
            {
                attempts++;
                Console.WriteLine("Incorrect PIN!");

                if (attempts == 3)
                {
                    isLocked = true;
                    Console.WriteLine("Account Temporarily Locked!");
                    return false;
                }
            }
        }

        return true;
    }

    // Add transaction
    private void AddTransaction(string type, decimal amount)
    {
        Transaction transaction = new Transaction(
            nextTransactionId,
            type,
            amount,
            balance
        );

        transactions.Add(transaction);

        nextTransactionId++;
        totalTransactions++;
    }

    // Deposit
    public void Deposit(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is Inactive!");
        }
        else if (amount > 0)
        {
            balance += amount;

            AddTransaction("Deposit", amount);

            Console.WriteLine("Deposit Successful!");
            Console.WriteLine("Updated Balance: Rs. " + balance);
        }
        else
        {
            Console.WriteLine("Deposit Amount Must Be Greater Than Zero!");
        }
    }

    // Withdraw
    public void Withdraw(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is Inactive!");
        }
        else if (amount <= 0)
        {
            Console.WriteLine("Invalid Withdrawal Amount!");
        }
        else if (amount > MAXIMUM_WITHDRAWAL)
        {
            Console.WriteLine("Maximum Withdrawal Limit is Rs. 25000!");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient Balance!");
        }
        else if (balance - amount < MINIMUM_BALANCE)
        {
            Console.WriteLine("Minimum Balance of Rs. 500 Must Be Maintained!");
        }
        else
        {
            balance -= amount;

            AddTransaction("Withdrawal", amount);

            Console.WriteLine("Withdrawal Successful!");
            Console.WriteLine("Remaining Balance: Rs. " + balance);
        }
    }

    // Check balance
    public decimal CheckBalance()
    {
        if (!isActive)
        {
            Console.WriteLine("Account is Inactive!");
            return 0;
        }

        return balance;
    }

    // Display account details
    public void DisplayAccountDetails()
    {
        Console.WriteLine("\n====================================");
        Console.WriteLine("         BANK ACCOUNT DETAILS");
        Console.WriteLine("====================================");

        Console.WriteLine("Bank Name       : " + bankName);
        Console.WriteLine("Account Number  : " + accountNumber);
        Console.WriteLine("Account Holder  : " + accountHolderName);
        Console.WriteLine("Account Type    : " + accountType);
        Console.WriteLine("Account Balance : Rs. " + balance);
        Console.WriteLine("Account Status  : " + (isActive ? "Active" : "Inactive"));
        Console.WriteLine("Account Created : " + accountCreatedDate);
        Console.WriteLine("Customer Type   : " + GetCustomerCategory());
    }

    // Customer category
    public string GetCustomerCategory()
    {
        if (balance >= 100000)
            return "Platinum";
        else if (balance >= 50000)
            return "Gold";
        else if (balance >= 10000)
            return "Silver";
        else
            return "Regular";
    }

    // Display transactions
    public void DisplayTransactions()
    {
        Console.WriteLine("\n===== TRANSACTION HISTORY =====");

        if (transactions.Count == 0)
        {
            Console.WriteLine("No Transactions Found!");
            return;
        }

        foreach (Transaction transaction in transactions)
        {
            transaction.DisplayTransaction();
        }
    }

    // Interest calculation
    public decimal CalculateInterest()
    {
        decimal interestRate = accountType switch
        {
            "Savings" => 4.0m,
            "Current" => 0.0m,
            "Salary" => 3.5m,
            _ => 0.0m
        };

        decimal projectedBalance = balance;

        Console.WriteLine("\n===== 5 YEARS INTEREST PROJECTION =====");

        for (int year = 1; year <= 5; year++)
        {
            decimal interest = projectedBalance * interestRate / 100;
            projectedBalance += interest;

            Console.WriteLine(
                "Year " + year +
                " Balance: Rs. " + projectedBalance.ToString("F2"));
        }

        return projectedBalance;
    }

    // Process multiple deposits using continue
    public void ProcessMultipleDeposits()
    {
        Console.Write("How many deposits do you want to enter? ");

        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
        {
            Console.WriteLine("Invalid Number of Deposits!");
            return;
        }

        for (int i = 1; i <= count; i++)
        {
            Console.Write("Enter Deposit Amount " + i + ": ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) ||
                amount <= 0)
            {
                Console.WriteLine("Invalid Amount! Skipping...");
                continue;
            }

            Deposit(amount);
        }
    }

    // Transfer amount
    public void TransferAmount(BankAccount receiver, decimal amount)
    {
        if (!isActive || !receiver.isActive)
        {
            Console.WriteLine("Both Accounts Must Be Active!");
        }
        else if (receiver == this)
        {
            Console.WriteLine("Cannot Transfer to the Same Account!");
        }
        else if (amount <= 0)
        {
            Console.WriteLine("Invalid Transfer Amount!");
        }
        else if (amount > MAXIMUM_WITHDRAWAL)
        {
            Console.WriteLine("Maximum Transfer Limit is Rs. 25000!");
        }
        else if (balance - amount < MINIMUM_BALANCE)
        {
            Console.WriteLine("Insufficient Balance!");
        }
        else
        {
            balance -= amount;
            receiver.balance += amount;

            AddTransaction("Transfer Sent", amount);
            receiver.AddTransaction("Transfer Received", amount);

            Console.WriteLine("\nTransfer Successful!");
            Console.WriteLine("Sender Balance: Rs. " + balance);
            Console.WriteLine("Receiver Balance: Rs. " + receiver.balance);
        }
    }

    // Pass by value
    public decimal CalculateAnnualInterest(decimal amount, decimal rate)
    {
        decimal interest = amount * rate / 100;
        return interest;
    }

    // ref parameter
    public void UpdateBalance(ref decimal balance, decimal amount)
    {
        balance += amount;
    }

    // out parameters
    public void CalculateLoanDetails(
        decimal principal,
        decimal rate,
        int years,
        out decimal interest,
        out decimal totalRepayment,
        out decimal monthlyInstallment)
    {
        interest = (principal * rate * years) / 100;
        totalRepayment = principal + interest;
        monthlyInstallment = totalRepayment / (years * 12);
    }

    // Static method: display bank name
    public static void DisplayBankName()
    {
        Console.WriteLine("Welcome to " + bankName);
    }

    // Static method: display statistics
    public static void DisplayBankStatistics()
    {
        Console.WriteLine("\n===== BANK STATISTICS =====");
        Console.WriteLine("Bank Name           : " + bankName);
        Console.WriteLine("Total Accounts      : " + totalAccounts);
        Console.WriteLine("Total Transactions  : " + totalTransactions);
    }

    // Static method: validate account number
    public static bool ValidateAccountNumber(long number)
    {
        return number >= 1000000000 && number <= 9999999999;
    }

    // Static method: display menu
    public static void DisplayMenu()
    {
        Console.WriteLine("\n====================================");
        Console.WriteLine("      BANKING MANAGEMENT SYSTEM");
        Console.WriteLine("====================================");
        Console.WriteLine("1. Create Bank Account");
        Console.WriteLine("2. Deposit Amount");
        Console.WriteLine("3. Withdraw Amount");
        Console.WriteLine("4. Check Balance");
        Console.WriteLine("5. Display Account Details");
        Console.WriteLine("6. Display Transaction History");
        Console.WriteLine("7. Calculate Interest");
        Console.WriteLine("8. Transfer Amount");
        Console.WriteLine("9. Display Bank Statistics");
        Console.WriteLine("10. Exit");
    }
}