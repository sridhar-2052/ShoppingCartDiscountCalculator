
using System;
using ShoppingApp;
using Xunit;

namespace ShoppingApp.Tests
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculator calculator =
            new DiscountCalculator();

        // Test 1: Standard 10% discount
        [Fact]
        public void CalculateFinalPrice_WithTenPercentDiscount_Returns900()
        {
            decimal result =
                calculator.CalculateFinalPrice(1000m, 10m);

            Assert.Equal(900m, result);
        }

        // Test 2: Zero discount
        [Fact]
        public void CalculateFinalPrice_WithZeroDiscount_ReturnsOriginalPrice()
        {
            decimal result =
                calculator.CalculateFinalPrice(1000m, 0m);

            Assert.Equal(1000m, result);
        }

        // Test 3: Invalid discount greater than 100%
        [Fact]
        public void CalculateFinalPrice_WithDiscountGreaterThan100_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(1000m, 120m));
        }

        // Test 4: Negative original price
        [Fact]
        public void CalculateFinalPrice_WithNegativeOriginalPrice_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(-100m, 10m));
        }
    }
}
