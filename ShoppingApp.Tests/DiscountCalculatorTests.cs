
using System;
using Xunit;
using ShoppingApp;

namespace ShoppingApp.Tests
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculator calculator = new DiscountCalculator();

        [Fact]
        public void CalculateFinalPrice_StandardDiscount_Returns900()
        {
            decimal result = calculator.CalculateFinalPrice(1000m, 10m);

            Assert.Equal(900m, result);
        }

      
        [Fact]
        public void CalculateFinalPrice_ZeroDiscount_ReturnsOriginalPrice()
        {
            decimal result = calculator.CalculateFinalPrice(1000m, 0m);

            Assert.Equal(1000m, result);
        }

        
        [Fact]
        public void CalculateFinalPrice_InvalidDiscount_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(1000m, 120m));
        }

      
        [Fact]
        public void CalculateFinalPrice_NegativePrice_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(-1000m, 10m));
        }
    }
}
