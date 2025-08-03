namespace Checkout.Core.PricingRules;

public interface IPricingRule
{
   int CalculatePrice(int quantity, int unitPrice);
}