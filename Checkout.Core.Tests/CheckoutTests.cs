namespace Checkout.Core.Tests;

public class CheckoutTests
{
    [Test]
    public void NoItemsScanned_ShouldReturnZero()
    {
        var checkout = new Checkout();
        int price = checkout.GetTotalPrice();
        
        Assert.That(price, Is.EqualTo(0));
    }
}
