using Checkout.Core.PricingRules;

namespace Checkout.Core;

public class Checkout:ICheckout
{
    private readonly Dictionary<string, int> _scannedItems = new();
    private readonly Dictionary<string, StoreItem> _storeItems;

    public Checkout(Dictionary<string, StoreItem> storeItems)
    {
        _storeItems = storeItems;
    }

    public int GetTotalPrice()
    {
        int total = 0;
        foreach (var item in _scannedItems)
        {
            int quantity = item.Value;
            string sku = item.Key;
            var product = _storeItems[sku];
            total += product.PricingRule.CalculatePrice(quantity, product.UnitPrice);
        }
     
        return total;
    }

    public void Scan(string item)
    {
        if(!_scannedItems.TryAdd(item, 1))
            _scannedItems[item]++;
    }
}
