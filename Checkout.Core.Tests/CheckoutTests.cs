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

    [Test]
    public void ScanSingleItemA_ShouldReturnCorrectPrice()
    {
        var checkout = new Checkout();
        
        checkout.Scan("A");
        int total = checkout.GetTotalPrice();
        
        Assert.That(total, Is.EqualTo(50));
    }

    [Test]
    public void ScanSingleItemB_ShouldReturnCorrectPrice()
    {
        var checkout = new Checkout();
        
        checkout.Scan("B");
        int total = checkout.GetTotalPrice();
        
        Assert.That(total, Is.EqualTo(30));
    }

    [Test]
    public void ScanDifferentItems_ShouldReturnCorrectTotalPrice()
    {
        var checkout = new Checkout();
        
        checkout.Scan("A");
        checkout.Scan("B");
        
        int total = checkout.GetTotalPrice();

        Assert.That(total, Is.EqualTo(80));
    }

    [Test]
    public void ScanTwoItemsA_ShouldReturnRegularPrice()
    {
        var checkout = new Checkout();
        
        checkout.Scan("A");
        checkout.Scan("A");
        
        int total = checkout.GetTotalPrice();
        
        Assert.That(total,Is.EqualTo(100));
    }

    [Test]
    public void ScanThreeItemsA_ShouldApplyBulkDiscount()
    {
        var checkout = new Checkout();
        
        checkout.Scan("A");
        checkout.Scan("A");
        checkout.Scan("A");
        var total = checkout.GetTotalPrice();

        Assert.That(total, Is.EqualTo(130));
    }
}
