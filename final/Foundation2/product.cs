using System;

public class Product
{
    private string _name;
    private string _productID;
    private double _price;
    private int _quantity;
    public Product(string name, string ID, double price, int quantity)
    {
        _name=name;
        _productID=ID;
        _price=price;
        _quantity=quantity;
    }
    public double GetTotalCost()
    {
        return _quantity * _price;
    }
    public string GetName()
    {
        return _name;
    }
    public string GetProductId()
    {
        return _productID;
    }
}