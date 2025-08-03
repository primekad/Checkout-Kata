using Checkout.Core.PricingRules;

namespace Checkout.Core;

public class StoreItem
{
    public string Sku { get; }
    public int UnitPrice { get; }
    public IPricingRule PricingRule { get; }

    public StoreItem(string sku, int unitPrice, IPricingRule pricingRule)
    {
        Sku = sku;
        UnitPrice = unitPrice;
        PricingRule = pricingRule;
    }
}