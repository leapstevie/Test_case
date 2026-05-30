using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calculator; 

namespace Calculator.Test;

[TestClass]
public sealed class CalculatorTesting
{
    private Calculation _calculation;

    [TestInitialize]
    public void TestInitialize()
    {
        _calculation = new Calculation();
    }

    [TestMethod]
    public void Sum_TwoPlusTwo_ReturnsFour()
    {
        // Arrange
        int a = 2;
        int b = 2;

        // Act
        var result = _calculation.Sum(a, b);

        // Assert
        Assert.AreEqual(4, result);
    }

    [TestMethod]
    public void Sum_NegativeNumbers_ReturnsCorrectSum()
    {
        // Arrange
        int a = -2;
        int b = -2;

        // Act
        var result = _calculation.Sum(a, b);

        // Assert
        Assert.AreEqual(-4, result);
    }

    [TestMethod]
    public void Minus_TenMinusFive_ReturnsFive()
    {
        // Arrange
        int a = 10;
        int b = 5;

        // Act
        var result = _calculation.Minus(a, b);

        // Assert
        Assert.AreEqual(5, result);
    }

    [TestMethod]
    public void Multiply_ThreeTimesFour_ReturnsTwelve()
    {
        // Arrange
        int a = 3;
        int b = 4;

        // Act
        var result = _calculation.Multiply(a, b);

        // Assert
        Assert.AreEqual(12, result);
    }

    [TestMethod]
    public void Divide_TenDividedByTwo_ReturnsFive()
    {
        // Arrange
        int a = 10;
        int b = 2;

        // Act
        var result = _calculation.Divide(a, b);

        // Assert
        Assert.AreEqual(5, result);
    }

    [TestMethod]
    public void Divide_ByZero_ThrowsException()
    {
        // Arrange
        int a = 10;
        int b = 0;

        // Act & Assert
        Assert.ThrowsException<DivideByZeroException>(() => _calculation.Divide(a, b));
    }
}