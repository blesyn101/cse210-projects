using System;
public class Address
{
    private string _street = "";
    private string _city = "";
    private string _state = "";
    private string _country = "";
    
    // Constructor
    public Address(string street, string city, string state, string country)
    {
        _street = street;
        _city = city;
        _state = state;
        _country = country;
    }
    // Method to check if isUSA
    public bool IsInUSA()
    {
        string country =_country.Trim().ToUpper();
        return country == "USA" || country == "UNITED STATES" || country == "US";
    }
    // Getters
    public string GetFullAddress()
    {
        return $"{_street}, {_city}, {_state}\n{_country}";
    }
}