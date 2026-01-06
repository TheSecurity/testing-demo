namespace UnitTesting.Api;
public class ProductRepository : IProductRepository
{
    private readonly static List<Product> _products = [];

    public Product? GetById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public IEnumerable<Product> GetAll()
    {
        return _products.ToList();
    }

    public void Add(Product product)
    {
        if (_products.Any(p => p.Id == product.Id))
            throw new Exception($"Product with ID {product.Id} already exists.");

        _products.Add(product);
    }
}
