# Getting Started

This example connects a product page to a warehouse. It also shows how a test can replace the
warehouse with a fixed answer while keeping the same page instance.

Use a .NET 9 console project with a reference to Interactions. The snippets in this guide assume the
standard .NET implicit usings. Each C# block is a standalone example.

## Connect the page and the warehouse

```csharp
using Interactions;

var stock = new Query<string, int>();
var page = new ProductPage(stock);

using (Warehouse.Connect(stock))
{
    Console.WriteLine(page.Describe("A17")); // A17: 12 in stock
}

using (stock.Handle(_ => 0))
{
    Console.WriteLine(page.Describe("A17")); // A17: sold out
}

sealed class ProductPage(IQuery<string, int> stock)
{
    public string Describe(string sku)
    {
        int count = stock.Send(sku);
        return count == 0 ? $"{sku}: sold out" : $"{sku}: {count} in stock";
    }
}

static class Warehouse
{
    public static IDisposable Connect(IHandleable<string, int> target)
    {
        var inventory = new Dictionary<string, int> { ["A17"] = 12 };
        return target.Handle(sku => inventory.GetValueOrDefault(sku));
    }
}
```

1. Startup code creates a single query. It passes the calling interface to `ProductPage`.
2. `Warehouse.Connect` receives the registration interface. It attaches a delegate and returns the
   registration to the code that owns the connection.
3. `Describe` calls `Send`. The attached delegate supplies the count.
4. Leaving the first `using` block removes that registration. The second block provides a fixed answer
   using the same query.

Only the startup code names both modules. In a larger application this code usually lives in the
composition root, where the application constructs and connects its objects.

## What happens between registrations?

Calling `Send` after the first block and before the second throws `MissingHandlerException`.
A count of zero is a valid answer from a connected provider. A missing provider means the application
cannot answer the question.

Attaching the second handler before disposing the first throws `InvalidOperationException`.
Keep the registration alive for as long as calls should succeed.

Continue with [Core Concepts](core-concepts.md) or see [Common Patterns](common-patterns.md)
for a complete read, update, and notification flow.
