using SalesAnalytics.Models;

namespace SalesAnalytics.Services;

/// <summary>
/// All business insights are written ONLY with LINQ.
/// No foreach loops and no if statements are used anywhere in this class.
/// </summary>
public class SalesAnalyticsService
{
    private readonly IReadOnlyList<Order> _orders;

    public SalesAnalyticsService(IEnumerable<Order> orders)
    {
        _orders = orders.ToList();
    }

    // 1. Filtering (Where) - delivered orders
    public List<Order> GetDeliveredOrders() =>
        _orders.Where(o => o.IsDelivered).ToList();

    // 2. Filtering - pending (not yet delivered) orders
    public List<Order> GetPendingOrders() =>
        _orders.Where(o => !o.IsDelivered).ToList();

    // 3. Filtering + Sorting - high-value orders above a limit, highest first
    public List<Order> GetHighValueOrders(decimal minimumAmount) =>
        _orders.Where(o => o.TotalAmount > minimumAmount)
               .OrderByDescending(o => o.TotalAmount)
               .ToList();

    // 4. Aggregation - total revenue (all orders) and delivered revenue
    public decimal GetTotalRevenue() => _orders.Sum(o => o.TotalAmount);

    public decimal GetDeliveredRevenue() =>
        _orders.Where(o => o.IsDelivered).Sum(o => o.TotalAmount);

    // 5. Aggregation - average, highest and lowest order value
    public (decimal Average, decimal Highest, decimal Lowest) GetOrderValueStats() =>
        (_orders.Average(o => o.TotalAmount), _orders.Max(o => o.TotalAmount), _orders.Min(o => o.TotalAmount));

    // 6. Grouping + Projection - revenue report per category
    public List<CategoryReport> GetCategoryReport() =>
        _orders.GroupBy(o => o.Category)
               .Select(g => new CategoryReport(
                   g.Key,
                   g.Count(),
                   g.Sum(o => o.TotalAmount),
                   Math.Round(g.Average(o => o.TotalAmount), 2)))
               .OrderByDescending(r => r.TotalRevenue)
               .ToList();

    // 7. Top-selling category
    public CategoryReport? GetTopCategory() =>
        GetCategoryReport().FirstOrDefault();

    // 8. Top N customers by spending
    public List<CustomerSpend> GetTopCustomers(int count) =>
        _orders.GroupBy(o => o.CustomerName)
               .Select(g => new CustomerSpend(g.Key, g.Sum(o => o.TotalAmount)))
               .OrderByDescending(c => c.TotalSpent)
               .Take(count)
               .ToList();

    // 9. Delivery summary with percentage
    public DeliverySummary GetDeliverySummary()
    {
        int delivered = _orders.Count(o => o.IsDelivered);
        int pending = _orders.Count(o => !o.IsDelivered);
        double rate = Math.Round(delivered * 100.0 / Math.Max(_orders.Count, 1), 2);
        return new DeliverySummary(delivered, pending, rate);
    }

    // 10. Quantifiers - Any / All / Contains
    public bool HasOrderAbove(decimal amount) => _orders.Any(o => o.TotalAmount > amount);

    public bool AllOrdersHavePositiveAmount() => _orders.All(o => o.TotalAmount > 0);

    public bool SellsCategory(string category) =>
        _orders.Select(o => o.Category).Contains(category, StringComparer.OrdinalIgnoreCase);

    // 11. Distinct categories in alphabetical order
    public List<string> GetDistinctCategories() =>
        _orders.Select(o => o.Category).Distinct().OrderBy(c => c).ToList();

    // 12. Customers whose name starts with a letter
    public List<string> GetCustomersStartingWith(char letter) =>
        _orders.Where(o => o.CustomerName.StartsWith(letter.ToString(), StringComparison.OrdinalIgnoreCase))
               .Select(o => o.CustomerName)
               .ToList();

    // 13. Query syntax version - pending Electronics orders (needs follow-up)
    public List<Order> GetPendingElectronicsOrders() =>
        (from o in _orders
         where o.Category == "Electronics" && !o.IsDelivered
         orderby o.TotalAmount descending
         select o).ToList();

    // 14. Element operators - single order lookup
    public Order? FindOrder(int orderId) =>
        _orders.FirstOrDefault(o => o.OrderId == orderId);
}
