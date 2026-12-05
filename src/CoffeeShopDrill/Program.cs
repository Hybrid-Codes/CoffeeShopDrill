using System.IO.Pipelines;
using CoffeeShopDrill.Menu;
using CoffeeShopDrill.Orders;
using CoffeeShopDrill.Pricing;
using Microsoft.Extensions.DependencyInjection;

// 1. Register: tell the container which class to hand out for each type
ServiceCollection? services = new();
services.AddScoped<IPriceList, MenuPriceList>();
// This line is used for testing and hot swapping classes in DI
// services.AddSingleton<IPriceList>(sp => new FixedPriceList(20m)); // When registering the same interface twice in DI, the last registration wins
services.AddScoped<OrderService>();
// TODO: register OrderService (pick its lifetime)

// 2. Build the container
using ServiceProvider? provider = services.BuildServiceProvider();
using IServiceScope? scope = provider.CreateScope();

// 3. Ask for an OrderService. The container builds it and passes a MenuPriceList into its constructor.
OrderService? orderService = scope.ServiceProvider.GetRequiredService<OrderService>();

// TODO 1: build the order
// TODO 2: print the receipt lines and the total
IEnumerable <MenuItem> items =
[
    new CoffeeDrink("Flat White", DrinkSizes.Large),
    new CoffeeDrink("Cappuccino", DrinkSizes.Regular),
    new DailySpecial("Blueberry Muffin", 10m)
];

List<string>? receipt = orderService.GetReceipt(items);
decimal total = orderService.GetTotal(items);

foreach (string? receiptLine in receipt)
{
    Console.WriteLine(receiptLine);
}

Console.WriteLine($"Total: R{total:0.00}");

// var drink = new DailySpecial("Flat White", 10m);
// var result = drink.CalculatePrice(8m);
// Console.WriteLine(drink.Describe(result));   // should print 53.20
