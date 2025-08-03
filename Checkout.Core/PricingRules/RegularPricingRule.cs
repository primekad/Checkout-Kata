namespace Checkout.Core.PricingRules;

public class RegularPricingRule:IPricingRule
{
    public int CalculatePrice(int quantity, int unitPrice)
    {
        return quantity * unitPrice;
    }
}