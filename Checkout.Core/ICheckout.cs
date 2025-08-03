namespace Checkout.Core;

public interface ICheckout
{
    int GetTotalPrice();
    void Scan(string item);
}