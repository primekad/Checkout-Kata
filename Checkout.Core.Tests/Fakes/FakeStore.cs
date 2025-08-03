namespace Checkout.Core.Tests.Fakes;

public class FakeStore: IStore
{
    private readonly Dictionary<string, StoreItem> _inventory;

    public FakeStore(Dictionary<string, StoreItem> inventory)
    {
        _inventory = inventory;
    }
    public StoreItem GetItem(string sku)
    {
        return _inventory[sku];
    }

    public bool ItemExists(string sku)
    {
        return _inventory.ContainsKey(sku);
    }
}