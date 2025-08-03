using Checkout.Core.PricingRules;
using Checkout.Core.Tests.Fakes;

namespace Checkout.Core.Tests;

public class CheckoutTests
{
    Dictionary<string, StoreItem> _itemsInStore;
    IStore _store;
    
    [SetUp]
    public void Setup()
    {
        //set up items in store
        _itemsInStore = new Dictionary<string, StoreItem>
        {
            { "A", new StoreItem("A", 50, new BulkDiscountPricingRule(3, 130)) },
            { "B", new StoreItem("B", 30, new BulkDiscountPricingRule(2, 45)) },
            { "C", new StoreItem("C", 20, new RegularPricingRule()) },
            { "D", new StoreItem("D", 15, new RegularPricingRule()) }
        };
        _store = new FakeStore(_itemsInStore);
    }
    
    [Test]
    public void NoItemsScanned_ShouldReturnZero()
    {
        var checkout = new Checkout(_store);
        int price = checkout.GetTotalPrice();
        
        Assert.That(price, Is.EqualTo(0));
    }

    [Test]
    public void ScanSingleItemA_ShouldReturnCorrectPrice()
    {
        var checkout = new Checkout(_store);
        
        checkout.Scan("A");
        int total = checkout.GetTotalPrice();
        
        Assert.That(total, Is.EqualTo(50));
    }

    [Test]
    public void ScanSingleItemB_ShouldReturnCorrectPrice()
    {
        var checkout = new Checkout(_store);
        
        checkout.Scan("B");
        int total = checkout.GetTotalPrice();
        
        Assert.That(total, Is.EqualTo(30));
    }

    [Test]
    public void ScanDifferentItems_ShouldReturnCorrectTotalPrice()
    {
        var checkout = new Checkout(_store);
        
        checkout.Scan("A");
        checkout.Scan("B");
        
        int total = checkout.GetTotalPrice();

        Assert.That(total, Is.EqualTo(80));
    }

    [Test]
    public void ScanTwoItemsA_ShouldReturnRegularPrice()
    {
        var checkout = new Checkout(_store);
        
        checkout.Scan("A");
        checkout.Scan("A");
        
        int total = checkout.GetTotalPrice();
        
        Assert.That(total,Is.EqualTo(100));
    }

    [Test]
    public void ScanThreeItemsA_ShouldApplyBulkDiscount()
    {
        var checkout = new Checkout(_store);
        
        checkout.Scan("A");
        checkout.Scan("A");
        checkout.Scan("A");
        var total = checkout.GetTotalPrice();

        Assert.That(total, Is.EqualTo(130));
    }

    [Test]
    public void ScanSixItemsA_ShouldApplyMultipleBulkDiscounts()
    {
        var checkout = new Checkout(_store);

        checkout.Scan("A");
        checkout.Scan("A");
        checkout.Scan("A");
        checkout.Scan("A");
        checkout.Scan("A");
        checkout.Scan("A");
        var total = checkout.GetTotalPrice();

        Assert.That(total, Is.EqualTo(260));
    }
    
    [Test]
    public void ScanFourItemsA_ShouldApplyBulkDiscountPlusRegularPrice()
    {
        var checkout = new Checkout(_store);

        checkout.Scan("A");
        checkout.Scan("A");
        checkout.Scan("A");
        checkout.Scan("A");

        var total = checkout.GetTotalPrice();

        Assert.That(total, Is.EqualTo(180));
    }
    
    [Test]
    public void ScanTwoItemsB_ShouldApplyBulkDiscount()
    {
        var checkout = new Checkout(_store);

        checkout.Scan("B");
        checkout.Scan("B");

        var total = checkout.GetTotalPrice();

        Assert.That(total, Is.EqualTo(45));
    }
    
    [Test]
    public void ScanRegularPricedItems_ShouldReturnStandardPrice()
    {
        var checkout = new Checkout(_store);

        checkout.Scan("C");
        checkout.Scan("D");

        var total = checkout.GetTotalPrice();

        Assert.That(total, Is.EqualTo(35));
    }
    
    [Test]
    public void ScanUnknownItem_ShouldThrowException()
    {
        var checkout = new Checkout(_store);

        var exception = Assert.Throws<InvalidOperationException>(() => checkout.Scan("E"));
        Assert.That(exception.Message, Does.Contain("Item E does not exist in store"));
    }
}
