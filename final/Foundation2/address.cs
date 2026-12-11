using System;

public class Address
{
    private string _street;
    private string _city;
    private string _state;
    private string _country;
    public Address(string street, string city, string state, string country)
    {
        _street=street;
        _city=city;
        _state=street;
        _country=country;
    }
    public bool IsInUSA()
    {
        return _country == "USA";
    }
    public string GetAddress()
    {
        return "Address line 1: " + _street + "\nCity: " + _city + "\nState: " + _state + "\nCountry: " + _country;
    }
}