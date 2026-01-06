
using UnitTesting.Api;

namespace UnitTesting;
public class MathServiceTests
{
    // AAA: Arrange, Act, Assert

    [Theory]
    [InlineData(5, 3, 8)]
    [InlineData(5, 5, 10)]
    public void Add_ShouldReturnCorrectSum(int a, int b, int expected)
    {
        //Arrange
        var mathService = new MathService();

        //Act
        var result = mathService.Add(a, b);

        //Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Divide_ShouldReturnCorrectResult()
    {
        //Arrange
        var mathService = new MathService();
        int a = 10;
        int b = 2;
        int expectedQuotient = 5;

        //Act
        var result = mathService.Divide(a, b);

        //Assert
        Assert.Equal(expectedQuotient, result);
    }

    [Fact]
    public void Divide_ByZero_ShouldThrowException()
    {
        //Arrange
        var mathService = new MathService();
        int a = 10;
        int b = 0;
        //Act & Assert
        Assert.Throws<DivideByZeroException>(() => mathService.Divide(a, b));
    }
}
