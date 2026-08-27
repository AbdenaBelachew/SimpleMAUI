using Xunit;
using MauiPosAssessment.Models;
using MauiPosAssessment.Services;

namespace MauiPosAssessment.Tests;

public class CartLogicTests
{
    static CartItem Item(decimal price, int qty) =>
        new(new Product
        {
            Id = 1,
            Price = price,
            Name = "Test"
        }, qty);

    [Fact]
    public void Empty_cart_is_zero()
    {
        var items = Array.Empty<CartItem>();

        Assert.Equal(0, CartLogic.Subtotal(items));
        Assert.Equal(0, CartLogic.Tax(items));
        Assert.Equal(0, CartLogic.GrandTotal(items));
    }

    [Fact]
    public void Calculates_8_5_percent_tax()
    {
        var items = new[]
        {
            Item(10m, 1)
        };

        Assert.Equal(10m, CartLogic.Subtotal(items));
        Assert.Equal(0.85m, CartLogic.Tax(items));
        Assert.Equal(10.85m, CartLogic.GrandTotal(items));
    }

    [Fact]
    public void Multiple_quantities_work()
    {
        var items = new[]
        {
            Item(2.50m, 2),
            Item(3m, 1)
        };

        Assert.Equal(8m, CartLogic.Subtotal(items));
        Assert.Equal(0.68m, CartLogic.Tax(items));
        Assert.Equal(8.68m, CartLogic.GrandTotal(items));
    }

    [Fact]
    public void Zero_quantity_is_ignored()
    {
        var items = new[]
        {
            Item(10m, 0)
        };

        Assert.Equal(0m, CartLogic.GrandTotal(items));
    }

    [Fact]
    public void Tax_is_rounded()
    {
        var items = new[]
        {
            Item(3.25m, 1)
        };

        Assert.Equal(0.28m, CartLogic.Tax(items));
    }
}