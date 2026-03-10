using System;

//Question 1-Bank Account Class
public class BankAccount 
{
	//decalre attribute
	public string accountNumber;
	public string accountHolderName;
	public string accountType;
	public double balance;

	//Create Constructor to initialize attribute
	public BankAccount(string accNo, string holderName, string type, double bal)
	{
		accountNumber = accNo;
		accountHolderName=holderName;
		accountType = type;
		balance = bal;
	}

	//Peform Display Method
	public void displayAccountInfo()
	{
		Console.WriteLine("Account Number : " + accountNumber);
		Console.WriteLine("Account Holder Name : " + accountHolderName);
		Console.WriteLine("Account Type : " + accountType);
		Console.WriteLine("Account Balance : " + balance);
	}
		
}
