using MiniInventory.Models;

namespace MiniInventory.Services;

public class ProductService
{
    private readonly List<Product> _products = new()
    {
        new Product(1, "Keyboard", 750),
        new Product(2, "Mouse", 350),
        new Product(3, "Monitor", 4500),
        new Product(4, "Laptop", 15000) 
    };

    private int _nextId = 4;

    public IReadOnlyList<Product> GetAll() => _products.ToList();

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public (bool IsValid, Product? Product) Create(CreateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Price < 0)
        {
            return (false, null);
        }

        var product = new Product(_nextId++, request.Name, request.Price);
        _products.Add(product);
        return (true, product);
    }

    public bool Delete(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null)
        {
            return false;
        }

        _products.Remove(product);
        return true;
    }
}
