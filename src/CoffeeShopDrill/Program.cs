using System.IO.Pipelines;
using CoffeeShopDrill.Menu;
using CoffeeShopDrill.Orders;
using CoffeeShopDrill.Pricing;
using Microsoft.Extensions.DependencyInjection;

// 1. Register: tell the container which class to hand out for each type
ServiceCollection? services = new();
services.AddScoped<IPriceList, MenuPriceList>();
services.AddScoped<OrderService>();
// TODO: register OrderService (pick its lifetime)

// 2. Build the container
using ServiceProvider? provider = services.BuildServiceProvider();
using IServiceScope? scope = provider.CreateScope();

// 3. Ask for an OrderService. The container builds it and passes a MenuPriceList into its constructor.
OrderService? orderService = scope.ServiceProvider.GetRequiredService<OrderService>();

// TODO 1: build the order
// TODO 2: print the receipt lines and the total
OrderService? order = new();
order.GetReceipt();
order.GetTotal();



// var drink = new DailySpecial("Flat White", 10m);
// var result = drink.CalculatePrice(8m);
// Console.WriteLine(drink.Describe(result));   // should print 53.20
