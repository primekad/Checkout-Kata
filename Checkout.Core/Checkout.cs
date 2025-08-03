namespace Checkout.Core;

public class Checkout:ICheckout
{
    private readonly Dictionary<string, int> _scannedItems = new();
    private readonly Dictionary<string, int> _priceList = new()
    {
        { "A", 50 },
        { "B", 30 },
        { "C", 20 },
        { "D", 15 }
    };
    public int GetTotalPrice()
    {
        int total = 0;
        foreach (var item in _scannedItems)
        {
            total += item.Value * _priceList[item.Key];
        }
     
        return total;
    }

    public void Scan(string item)
    {
        if(!_scannedItems.TryAdd(item, 1))
            _scannedItems[item]++;
    }
}
