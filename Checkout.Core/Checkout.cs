namespace Checkout.Core;

public class Checkout:ICheckout
{
    private readonly Dictionary<string, int> _scannedItems = new();
    public int GetTotalPrice()
    {
        if (_scannedItems.ContainsKey("A"))
            return _scannedItems["A"] * 50;
        return 0;
    }

    public void Scan(string item)
    {
        if(!_scannedItems.TryAdd(item, 1))
            _scannedItems[item]++;
    }
}
