using FluentAssertions;
using NUnit.Framework;
using ParallelAndNarrowChange.Field;

namespace ParallelAndNarrowChange.Tests;

[TestFixture]
public class ShoppingCartShould{
    private ShoppingCart _cart;

    [SetUp]
    public void SetUp(){
        _cart = new ShoppingCart();
    }

    [Test]
    public void calculate_the_final_price(){
        _cart.AddItem(10);

        _cart.CalculateProductsTotalPrice().Should().Be(10);
    }

    [Test]
    public void knows_the_number_of_items(){
        _cart.AddItem(10);

        _cart.TotalNumberOfProducts.Should().Be(1);
    }

    [Test]
    public void may_offer_discounts_when_there_at_least_one_expensive_product(){
        _cart.AddItem(120);

        _cart.HasAnyDiscount().Should().BeTrue();
    }

    [Test]
    public void does_not_offer_discount_for_cheap_products(){
        _cart.AddItem(10);

        _cart.HasAnyDiscount().Should().BeFalse();
    }
}