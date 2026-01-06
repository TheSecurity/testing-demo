using NSubstitute;
using UnitTesting.Api;

namespace UnitTesting;

public class ProductServiceTests
{
    private readonly IProductRepository _repoMock;
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        _repoMock = Substitute.For<IProductRepository>();
        _productService = new ProductService(_repoMock);
    }

    [Fact]
    public void GetProduct_ValidId_ShouldReturnProduct()
    {
        //Arrange
        var id = 1;
        _repoMock.GetById(Arg.Any<int>())
            .Returns(new Product { Id = id, Name = "...", Price = 1 });

        // Act
        var result = _productService.GetProduct(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result!.Id);
    }

    [Fact]
    public void GetProduct_ValidId_And_IdWasNotPresentInTheDictionary_ShouldReturnProduct()
    {
        //Arrange
        var id = 1;
        _repoMock.GetById(Arg.Any<int>())
            .Returns(new Product { Id = id, Name = "...", Price = 1 });

        // Act
        var result = _productService.GetProduct(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result!.Id);
    }

    [Fact]
    public void GetProduct_ThrowArgumentException_WhenIdIsNotValid()
    {
        //Arrange
        var id = -1;

        // Act
        var act = () => _productService.GetProduct(id);

        // Assert
        Assert.Throws<ArgumentException>(act);
        _repoMock.DidNotReceive()
            .GetById(Arg.Any<int>());
    }

    [Fact]
    public void GetProduct_NonExistentId_ShouldReturnNull()
    {
        //Arrange
        var id = 99;
        _repoMock.GetById(id)
            .Returns((Product?)null);
        // Act
        var result = _productService.GetProduct(id);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void AddProduct_ShouldCallRepositoryAdd()
    {
        //Arrange
        var product = new Product { Id = 1, Name = "Test", Price = 10 };

        // Act
        _productService.AddProduct(product);

        // Assert
        _repoMock.Received(1)
            .Add(Arg.Is<Product>(p => p.Id == product.Id
                    && p.Name == product.Name
                    && p.Price == product.Price));
    }
}

