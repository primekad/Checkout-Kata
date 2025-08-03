namespace Checkout.Core;

public interface IPricingRule
{
   int CalculatePrice(string item, int quantity);
}