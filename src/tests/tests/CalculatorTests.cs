using NUnit.Framework;
using MyApp;

namespace MyApp.Tests;

[TestFixture]
public class CalculatorTests
{
    [Test]
    [Category("Smoke")]
    [Category("Regression")]
    public void Add_ReturnsSum()
    {
        Assert.That(Calculator.Add(2, 3), Is.EqualTo(5));
    }

    [Test]
    [Category("Regression")]
    public void Subtract_ReturnsDifference()
    {
        Assert.That(Calculator.Subtract(10, 4), Is.EqualTo(6));
    }
}
