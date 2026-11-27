public class Customer
{
    // Private attributes
    private string _customerName;
    private Address _customerAddress;
    
    // Constructor
    public Customer(string customerName, Address customerAddress)
    {
        _customerName= customerName;
        _customerAddress = customerAddress;
    }

    // Method to check if customer is in USA or not
    public bool IsInUSA()
    {
        return _customerAddress.IsInUSA();
    }

    // Getters
    public string GetName()
    {
        return _customerName;
    }

    public Address GetAddress()
    {
        return _customerAddress;
    }
}