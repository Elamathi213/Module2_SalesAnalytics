using SalesAnalytics.Data;
using SalesAnalytics.Models;
using SalesAnalytics.Services;

// Printing helpers built with string.Join (no foreach loops)
static void PrintOrders(string title, IEnumerable<Order> orders) =>
    Console.WriteLine($"\n{title}\n{string.Join(Environment.NewLine, orders.Select(o => "  " + o).DefaultIfEmpty("  (none)"))}");

static void PrintLines(string title, IEnumerable<string> lines) =>
    Console.WriteLine($"\n{title}\n{string.Join(Environment.NewLine, lines.Select(l => "  " + l).DefaultIfEmpty("  (none)"))}");

Console.WriteLine("==============================================");
Console.WriteLine("     E-Commerce Sales Analytics Dashboard");
Console.WriteLine("==============================================");

var orders = SampleData.GetOrders();
var analytics = new SalesAnalyticsService(orders);

PrintOrders("All Orders:", orders);

PrintOrders("1. Delivered Orders:", analytics.GetDeliveredOrders());
PrintOrders("2. Pending Orders:", analytics.GetPendingOrders());
PrintOrders("3. High-Value Orders (above Rs.300, highest first):", analytics.GetHighValueOrders(300m));

Console.WriteLine("\n4. Revenue");
Console.WriteLine($"  Total revenue     : Rs.{analytics.GetTotalRevenue():N2}");
Console.WriteLine($"  Delivered revenue : Rs.{analytics.GetDeliveredRevenue():N2}");

var (average, highest, lowest) = analytics.GetOrderValueStats();
Console.WriteLine("\n5. Order Value Statistics");
Console.WriteLine($"  Average: Rs.{average:N2} | Highest: Rs.{highest:N2} | Lowest: Rs.{lowest:N2}");

PrintLines("6. Revenue by Category:",
    analytics.GetCategoryReport().Select(r =>
        $"{r.Category,-12} Orders: {r.OrderCount}  Revenue: Rs.{r.TotalRevenue,9:N2}  Avg: Rs.{r.AverageOrderValue:N2}"));

var top = analytics.GetTopCategory();
Console.WriteLine($"\n7. Top Category: {top?.Category ?? "N/A"} (Rs.{top?.TotalRevenue ?? 0:N2})");

PrintLines("8. Top 3 Customers:",
    analytics.GetTopCustomers(3).Select((c, index) => $"{index + 1}. {c.CustomerName,-8} Rs.{c.TotalSpent:N2}"));

var delivery = analytics.GetDeliverySummary();
Console.WriteLine("\n9. Delivery Summary");
Console.WriteLine($"  Delivered: {delivery.Delivered} | Pending: {delivery.Pending} | Delivery rate: {delivery.DeliveryRatePercent}%");

Console.WriteLine("\n10. Quick Checks");
Console.WriteLine($"  Any order above Rs.1000?        {analytics.HasOrderAbove(1000m)}");
Console.WriteLine($"  All orders have valid amount?   {analytics.AllOrdersHavePositiveAmount()}");
Console.WriteLine($"  Do we sell 'Books'?             {analytics.SellsCategory("Books")}");

PrintLines("11. Distinct Categories:", analytics.GetDistinctCategories());
PrintLines("12. Customers starting with 'B':", analytics.GetCustomersStartingWith('B'));
PrintOrders("13. Pending Electronics Orders (query syntax):", analytics.GetPendingElectronicsOrders());

var found = analytics.FindOrder(104);
Console.WriteLine($"\n14. Lookup Order #104: {found?.ToString() ?? "Not found"}");
