using System;

//Question 2-Customer Class
public class Customer
{
    //declare attribute
    private string customerID;
    private string customerName;
    private string phoneNumber;

    //Perform Setter and Getter Method
    public void SetCustomerID(string customerID)
    {
        this.customerID = customerID;
    }
    public void SetCustomerName(string customerName)
    {
        this.customerName = customerName;
    }
    public void SetPhoneNumber(string phoneNumber)
    {
        this.phoneNumber = phoneNumber;
    }

    public string GetCustomerID()
    {
        return customerID;
    }
    public string GetCustomerName()
    {
        return customerName;
    }
    public string GetPhoneNumber()
    { 
        return phoneNumber;
    }

    //Perform Display method
    public void displayCustomerInfo()
    {
        Console.WriteLine("Customer ID: " + customerID);
        Console.WriteLine("Customer Name: " + customerName);
        Console.WriteLine("Phone Number: " + phoneNumber);
    }
}
