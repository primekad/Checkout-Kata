namespace Checkout.Core.PricingRules;

public class BulkDiscountPricingRule:IPricingRule
{
    private readonly int _threshold;
    private readonly int _discountedPrice;

    public BulkDiscountPricingRule(int threshold, int discountedPrice)
    {
        _threshold = threshold;
        _discountedPrice = discountedPrice;
    }

    public int CalculatePrice(int quantity, int unitPrice)
    {
        int total = 0;

        int discountBundle = quantity / _threshold;
        int remainingItems = quantity % _threshold;
        total += (discountBundle * _discountedPrice) + (remainingItems * unitPrice);


        return total;
    }
}