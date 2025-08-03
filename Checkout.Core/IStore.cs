namespace Checkout.Core;

public interface IStore
{
    StoreItem GetItem(string sku);
    bool ItemExists(string sku);
}