
namespace UnitTesting.Api;

public class ProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public Product? GetProduct(int id)
    {
        if (id <= 0)
            throw new ArgumentException("ID must be positive");

        return _repo.GetById(id);
    }

    public IEnumerable<Product> GetAllProducts()
    {
        return _repo.GetAll();
    }

    public void AddProduct(Product product)
    {
        if (product.Price < 0)
            throw new ArgumentException("Price cannot be negative");

        if (true)
        {
            // ...
        }
        else
        {
            //...
        }

        _repo.Add(product);
    }
}
