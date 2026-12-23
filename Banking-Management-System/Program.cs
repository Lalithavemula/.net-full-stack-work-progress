using System;
using System.Collections.Generic;

class Program
{
    // Find account using account number
    static BankAccount? FindAccount(List<BankAccount> accounts)
    {
        Console.Write("\nEnter Account Number: ");

        if (!long.TryParse(Console.ReadLine(), out long number))
        {
            Console.WriteLine("Invalid Account Number!");
            return null;
        }

        foreach (BankAccount account in accounts)
        {
            if (account.accountNumber == number)
            {
                return account;
            }
        }

        Console.WriteLine("Account Not Found!");
        return null;
    }

    static void Main(string[] args)
    {
        List<BankAccount> accounts = new List<BankAccount>();

        int choice = 0;

        BankAccount.DisplayBankName();

        do
        {
            BankAccount.DisplayMenu();

            Console.Write("\nEnter Your Choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Please Enter a Valid Number!");
                continue;
            }

            switch (choice)
            {
                // Create account
                case 1:
                    BankAccount newAccount = new BankAccount();

                    newAccount.CreateAccount();

                    if (newAccount.isActive)
                    {
                        bool duplicate = false;

                        foreach (BankAccount account in accounts)
                        {
                            if (account.accountNumber == newAccount.accountNumber)
                            {
                                duplicate = true;
                                break;
                            }
                        }

                        if (duplicate)
                        {
                            Console.WriteLine("Account Number Already Exists!");
                            BankAccount.totalAccounts--;
                        }
                        else
                        {
                            accounts.Add(newAccount);
                        }
                    }

                    break;

                // Deposit
                case 2:
                    BankAccount? depositAccount = FindAccount(accounts);

                    if (depositAccount != null && depositAccount.VerifyPIN())
                    {
                        Console.WriteLine("\n1. Single Deposit");
                        Console.WriteLine("2. Multiple Deposits");

                        Console.Write("Choose Deposit Type: ");

                        if (int.TryParse(Console.ReadLine(), out int depositChoice))
                        {
                            if (depositChoice == 1)
                            {
                                Console.Write("Enter Deposit Amount: ");

                                if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                                    depositAccount.Deposit(amount);
                                else
                                    Console.WriteLine("Invalid Amount!");
                            }
                            else if (depositChoice == 2)
                            {
                                depositAccount.ProcessMultipleDeposits();
                            }
                            else
                            {
                                Console.WriteLine("Invalid Choice!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Choice!");
                        }
                    }

                    break;

                // Withdraw
                case 3:
                    BankAccount? withdrawAccount = FindAccount(accounts);

                    if (withdrawAccount != null && withdrawAccount.VerifyPIN())
                    {
                        Console.Write("Enter Withdrawal Amount: ");

                        if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                            withdrawAccount.Withdraw(amount);
                        else
                            Console.WriteLine("Invalid Amount!");
                    }

                    break;

                // Check balance
                case 4:
                    BankAccount? balanceAccount = FindAccount(accounts);

                    if (balanceAccount != null && balanceAccount.VerifyPIN())
                    {
                        Console.WriteLine(
                            "Current Balance: Rs. " +
                            balanceAccount.CheckBalance());
                    }

                    break;

                // Display account details
                case 5:
                    BankAccount? detailsAccount = FindAccount(accounts);

                    if (detailsAccount != null && detailsAccount.VerifyPIN())
                    {
                        detailsAccount.DisplayAccountDetails();
                    }

                    break;

                // Transaction history
                case 6:
                    BankAccount? historyAccount = FindAccount(accounts);

                    if (historyAccount != null && historyAccount.VerifyPIN())
                    {
                        historyAccount.DisplayTransactions();
                    }

                    break;

                // Calculate interest
                case 7:
                    BankAccount? interestAccount = FindAccount(accounts);

                    if (interestAccount != null && interestAccount.VerifyPIN())
                    {
                        interestAccount.CalculateInterest();
                    }

                    break;

                // Transfer
                case 8:
                    BankAccount? sender = FindAccount(accounts);

                    if (sender != null && sender.VerifyPIN())
                    {
                        BankAccount? receiver = FindAccount(accounts);

                        if (receiver != null)
                        {
                            Console.Write("Enter Transfer Amount: ");

                            if (decimal.TryParse(Console.ReadLine(), out decimal transferAmount))
                            {
                                sender.TransferAmount(receiver, transferAmount);
                            }
                            else
                            {
                                Console.WriteLine("Invalid Transfer Amount!");
                            }
                        }
                    }

                    break;

                // Bank statistics
                case 9:
                    BankAccount.DisplayBankStatistics();
                    break;

                // Exit
                case 10:
                    Console.WriteLine("\nThank You for Using ABC Bank!");
                    break;

                default:
                    Console.WriteLine("Invalid Menu Choice!");
                    break;
            }

        } while (choice != 10);

        Console.Write("\nEnter any character to see its integer value: ");

        int character = Console.Read();

        Console.WriteLine("\nInteger Value: " + character);

        Console.WriteLine("\nPress Any Key to Close...");
        Console.ReadKey();
    }
}