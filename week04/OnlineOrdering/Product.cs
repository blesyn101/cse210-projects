public class Product
{
    // Private attribution
    private string _productName = "";
    private string _productId = "";
    private double _productPrice = 0.0;
    private int _productQuantity = 0;

    // Constructor
    public Product(string productName, string productId, double productPrice, int productQuantity)
    {
        _productName = productName;
        _productId = productId;
        _productPrice = productPrice;
        _productQuantity = productQuantity;
    }

    // Getters
    public string GetProductName()
    {
        return _productName;
    }
    public string GetProductId()
    {
        return _productId;
    }
    public double GetProductPrice()
    {
        return _productPrice;
    }
    public int GetProductQuantity()
    {
        return _productQuantity;
    }

    // Setters
    public void SetProductName(string productName)
    {
        _productName = productName;
    }
    public void SetProductId(string productId)
    {
        _productId = productId;
    }
    public void SetProductPrice(double productPrice)
    {
        _productPrice = productPrice;
    }
    public void SetProductQuantity(int productQuantity)
    {
        _productQuantity = productQuantity;
    }

    // Method to calculate total price
    public double CalculateTotalPrice()
    {
        return _productPrice * _productQuantity;
    }
}