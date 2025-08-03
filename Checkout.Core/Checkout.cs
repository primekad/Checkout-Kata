using Checkout.Core.PricingRules;

namespace Checkout.Core;

public class Checkout:ICheckout
{
    private readonly Dictionary<string, int> _scannedItems = new();
    private readonly IStore _store;

    public Checkout(IStore store)
    {
        _store = store;
    }

    public int GetTotalPrice()
    {
        int total = 0;
        foreach (var item in _scannedItems)
        {
            int quantity = item.Value;
            string sku = item.Key;
            var storeItem = _store.GetItem(sku);
            total += storeItem.PricingRule.CalculatePrice(quantity, storeItem.UnitPrice);
        }
     
        return total;
    }

    public void Scan(string item)
    {
        if (!_store.ItemExists(item))
            throw new InvalidOperationException($"Item {item} does not exist in store");
        if(!_scannedItems.TryAdd(item, 1))
            _scannedItems[item]++;
    }
}
