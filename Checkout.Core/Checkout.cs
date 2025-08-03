namespace Checkout.Core;

public class Checkout:ICheckout
{
    private readonly Dictionary<string, int> _scannedItems = new();
    private readonly IPricingRule _pricingRule;

    public Checkout(IPricingRule pricingRule)
    {
        _pricingRule = pricingRule;
    }

    public int GetTotalPrice()
    {
        int total = 0;
        foreach (var item in _scannedItems)
        {
            total += _pricingRule.CalculatePrice(item.Key, item.Value);
        }
     
        return total;
    }

    public void Scan(string item)
    {
        if(!_scannedItems.TryAdd(item, 1))
            _scannedItems[item]++;
    }
}
