using System;
class Program
{
    static void Main(string[] args)
    {
        //Create customer object
        Customer customer1 = new Customer();
        customer1.SetCustomerID("C1111");
        customer1.SetCustomerName("Ahmad");
        customer1.SetPhoneNumber("0101234567");

        //Create bank account object
        BankAccount account1 = new BankAccount("A1111", "Ahmad", "Savings", 2000);

        //Perform deposit transaction
        Transaction depositTransaction1 = new Transaction("A1111", "Deposit", 500);
        double balanceAfterDeposit = depositTransaction1.deposit(account1.balance);
        account1.balance = balanceAfterDeposit;

        // Withdrawal transaction
        Transaction withdrawTransaction1 = new Transaction("A1111", "Withdraw", 1000);
        double balanceAfterWithdraw = withdrawTransaction1.withdraw(account1.balance);
        account1.balance = balanceAfterWithdraw;

        // Display information
        Console.WriteLine("----- Customer Information 1-----");
        customer1.displayCustomerInfo();

        Console.WriteLine("\n----- Account Information 1-----");
        account1.displayAccountInfo();

        Console.WriteLine("\n----- Deposit Transaction 1-----");
        depositTransaction1.displayTransactionInfo();

        Console.WriteLine("\n----- Withdrawal Transaction 1-----");
        withdrawTransaction1.displayTransactionInfo();
    }
}


