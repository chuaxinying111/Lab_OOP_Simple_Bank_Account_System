using System;

public class Transaction
{
	//declare attribute
	public string accountNumber;
	public string transactionType;
	public double amount;
	public double newBalance;

	public Transaction(string accNo, string type, double amt) 
	{ 
		accountNumber = accNo;
		transactionType = type;
		amount = amt;
	}
	//Perform Deposit method
	public double deposit(double balance) 
	{
		newBalance = balance + amount;
		return newBalance;
	}
	//Perform Withdraw method
	public double withdraw(double balance)
	{ 
		newBalance = balance - amount;
		return newBalance;
	}

	//Perfrom Display method
	public void displayTransactionInfo()
	{
		Console.WriteLine("Account Number: " + accountNumber);
		Console.WriteLine("Transaction Type: " + transactionType);
		Console.WriteLine("Amount: " + amount);
		Console.WriteLine("New Balance : " + newBalance);
	}
}
