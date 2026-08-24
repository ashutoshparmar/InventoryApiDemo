namespace InventoryApiDemo.Application.Common.Exceptions;

public class DuplicateProductException : Exception
{
    public DuplicateProductException(string productName)
        : base($"A product with the name '{productName}' already exists.")
    {
    }
}