

using System;

namespace ConsoleApp12.Exceptions;

internal class ProductCountIsZeroException : Exception
{
    public ProductCountIsZeroException()
    {
    }

    public ProductCountIsZeroException(string message)
        : base(message)
    {
    }

    public ProductCountIsZeroException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
public abstract class Product
{
    public string Name { get; set; }
    public double Price { get; set; }
    public int Count { get; set; }
    public Product(string name, double price, int count)
    {
        if (count <= 0)
        {
            throw new ProductCountIsZeroException("Product count cannot be zero or negative.");
        }
        Name = name;
        Price = price;
        Count = count;
    }
}











