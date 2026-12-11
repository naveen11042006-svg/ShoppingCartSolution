namespace DiscountCalculator
{
    public class DiscountCalculator
    {
        public decimal CalculateDiscount(decimal price, decimal discountPercentage)
        {
            if (price < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
            }

            if (discountPercentage < 0 || discountPercentage > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(discountPercentage),
                    "Discount percentage must be between 0 and 100.");
            }

            decimal discountAmount = price * (discountPercentage / 100);
            return price - discountAmount;
        }
    }
}