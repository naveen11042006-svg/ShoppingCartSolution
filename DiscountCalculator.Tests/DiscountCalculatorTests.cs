using Xunit;
using DiscountCalculatorType = DiscountCalculator.DiscountCalculator;

namespace DiscountCalculator.Tests
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculatorType calculator;

        public DiscountCalculatorTests()
        {
            calculator = new DiscountCalculatorType();
        }

        [Fact]
        public void CalculateDiscount_With10Percent_Returns900()
        {
            decimal price = 1000;
            decimal discount = 10;

            decimal result = calculator.CalculateDiscount(price, discount);

            Assert.Equal(900, result);
        }

        [Fact]
        public void CalculateDiscount_WithZeroDiscount_ReturnsOriginalPrice()
        {
            decimal result = calculator.CalculateDiscount(1000, 0);

            Assert.Equal(1000, result);
        }

        [Fact]
        public void CalculateDiscount_WithDiscountAbove100_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                calculator.CalculateDiscount(1000, 120));
        }

        [Fact]
        public void CalculateDiscount_WithNegativeDiscount_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                calculator.CalculateDiscount(1000, -10));
        }
    }
}