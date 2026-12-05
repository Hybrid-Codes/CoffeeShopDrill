using CoffeeShopDrill.Menu;
using CoffeeShopDrill.Orders;
using CoffeeShopDrill.Pricing;
using Microsoft.Extensions.DependencyInjection;

namespace CoffeeShopDrill.Tests;

// Stretch goal (README): test OrderService using FixedPriceList, so the tests don't depend on the real menu.
// Ideas:
//   - A Large drink with a fixed base price of 20 costs 28.00.
//   - A daily special can never go below zero.
//   - The total equals the sum of the item prices.
public class OrderServiceTests
{
    [Fact]
    public void Large_Drink_1_4_Times_base_price()
    {
        CoffeeDrink drink = new("Flat White", DrinkSizes.Large);
        decimal result = drink.CalculatePrice(20m);
        Assert.Equal(28.00m, result);
    }

    [Fact]
    public void CalculatePrice_DiscountBiggerThanPrice_ReturnsZero()
    {
        DailySpecial special = new("Blueberry Muffin", 10m);
        decimal result = special.CalculatePrice(5m);
        Assert.Equal(0m, result);
    }

    [Fact]
    public void Total_Equals_Sum_of_Item_Prices()
    {
        IPriceList fixedPriceList = new FixedPriceList(20m);
        OrderService orderService = new(fixedPriceList);

        IEnumerable <MenuItem> items =
        [
            new CoffeeDrink("Flat White", DrinkSizes.Large),
            new CoffeeDrink("Cappuccino", DrinkSizes.Regular),
            new DailySpecial("Blueberry Muffin", 10m)
        ];
        decimal result = orderService.GetTotal(items);
        
        Assert.Equal(62.00m, result);
    }

    [Fact]
    public void Receipt_Has_One_Line_Per_Item()
    {
        IPriceList fixedPriceList = new FixedPriceList(20m);
        OrderService orderService = new(fixedPriceList);

        IEnumerable <MenuItem> items =
        [
            new CoffeeDrink("Flat White", DrinkSizes.Large),
            new CoffeeDrink("Cappuccino", DrinkSizes.Regular),
            new DailySpecial("Blueberry Muffin", 10m)
        ];

        List<string> receipt = orderService.GetReceipt(items);

        Assert.Equal(3, receipt.Count);
    }
}
