using System.IO.Pipelines;
using CoffeeShopDrill.Menu;
using CoffeeShopDrill.Pricing;

namespace CoffeeShopDrill.Orders;

// TODO: Implement OrderService (README, step 4).
// Depends on IPriceList through its constructor. Produces receipt lines and a total for a list of menu items.
public class OrderService(IPriceList priceList)
{
    private decimal GetPrice(MenuItem menuItem)
    {
        decimal basePrice = priceList.GetBasePrice(menuItem.Name);
        decimal finalPrice = menuItem.CalculatePrice(basePrice);
        return finalPrice;
    }

    public List<string> GetReceipt(IEnumerable<MenuItem> items)
    {
        List<string> receiptList = [];

        foreach (MenuItem menuItem in items)
        {
            decimal price = GetPrice(menuItem);
            string receiptLine = menuItem.Describe(price);
            receiptList.Add(receiptLine);
        }
        return receiptList;
    }

    public decimal GetTotal(IEnumerable<MenuItem> items)
    {
        decimal total = 0.00m;
        foreach (MenuItem menuItem in items)
        {
            decimal price = GetPrice(menuItem);
            total += price;
        }
        return total;
    }
}
