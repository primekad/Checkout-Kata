namespace Checkout.Core;

public class PricingRule:IPricingRule
{
    private readonly Dictionary<string, int> _priceList = new()
    {
        { "A", 50 },
        { "B", 30 },
        { "C", 20 },
        { "D", 15 }
    };
    
    public int CalculatePrice(string item, int quantity)
    {
        int total = 0;
        int unitPrice = _priceList[item];
        if (item == "A" && quantity >= 3)
        {
            int discountBundle = quantity / 3;
            int remainingItems = quantity % 3; 
            total +=  (discountBundle* 130) +  (remainingItems* unitPrice);
        }
        else if(item == "B" && quantity >= 2)
        {
            int discountBundle = quantity / 2;
            int remainingItems = quantity % 2; 
            total +=  (discountBundle* 45) +  (remainingItems* unitPrice);
        }
        else
        {
            total += quantity * unitPrice;
        }

        return total;
    }
}