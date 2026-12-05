# Coffee Shop Drill

A small C# console app that prices a coffee shop order and prints a receipt.
I built it from a practice brief ([docs/BRIEF.md](docs/BRIEF.md)) to work on object-oriented design, dependency injection and unit testing in .NET.

## What it demonstrates

- **Abstract base class with polymorphism:** `MenuItem` defines the shape; `CoffeeDrink` and `DailySpecial` each calculate their own price and description.
- **Enum with an extension method:** `DrinkSizes` maps each size to a price multiplier (Small 1.0×, Regular 1.2×, Large 1.4×).
- **Interface-based design:** `OrderService` depends on `IPriceList`, not on a concrete class, so price sources can be swapped.
- **Dependency injection:** services are registered with `Microsoft.Extensions.DependencyInjection`, including a factory registration for a class that needs a constructor value.
- **Unit tests (xUnit):** pricing rules, edge cases (a discount can't make a price negative) and order totals, tested without the DI container.

## Project structure

```
src/CoffeeShopDrill/
  Menu/      MenuItem, CoffeeDrink, DailySpecial, DrinkSizes
  Pricing/   IPriceList, MenuPriceList, FixedPriceList
  Orders/    OrderService (receipt lines and order total)
  Program.cs DI setup and a sample order
tests/CoffeeShopDrill.Tests/
  OrderServiceTests.cs
docs/
  BRIEF.md   the original practice brief
```

## Running it

Requires the .NET 10 SDK.

```bash
dotnet run --project src/CoffeeShopDrill
dotnet test
```

Sample output with the real menu (`MenuPriceList`):

```
Flat White (Large): R53.20
Cappuccino (Regular): R43.20
Blueberry Muffin: R20.00 (daily special)
Total: R116.40
```

With `FixedPriceList(20m)` registered instead:

```
Flat White (Large): R28.00
Cappuccino (Regular): R24.00
Blueberry Muffin: R10.00 (daily special)
Total: R62.00
```

## Design note: why `FixedPriceList` exists

`MenuPriceList` holds the real menu prices. `FixedPriceList` returns the same base price for every item.
The tests use it so they check the pricing *logic* rather than the menu data:
if a menu price changes, the tests still pass, and they only fail when the calculation is wrong.
Switching the app between the two is a one-line change in the DI registration, because `OrderService` only knows about `IPriceList`.

## Design questions

**1. Why is `RoundToCents` not virtual?**

It doesn't need to be overridden. If every subclass could override the rounding, different items could round differently on the same receipt, which would give inconsistent totals.

**2. Why does `OrderService` take an `IPriceList` instead of a `MenuPriceList`?**

So the price list can be swapped without changing `OrderService`. It could be replaced with a better implementation, or with a test class. In this project that's `FixedPriceList`.

**3. What happens if you write `new MenuItem()`? Why?**

It fails to compile, because you can't create an instance of an abstract class or an interface. An abstract class is an incomplete blueprint: it can contain methods and properties with no implementation, so the compiler wouldn't know what code to run if you called them on a direct instance.

**4. If a new item type comes along (say, a tea with free refills), what changes and what stays the same?**

You add a new class, for example `TeaFreeRefills`, that inherits from `MenuItem` and overrides its methods, just like `CoffeeDrink` and `DailySpecial`. `OrderService` and `IPriceList` stay the same. This is the open/closed principle: open for extension, closed for modification.
