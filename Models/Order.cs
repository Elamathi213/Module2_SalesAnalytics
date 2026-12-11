namespace SalesAnalytics.Models;

/// <summary>Given data model from the question.</summary>
public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public bool IsDelivered { get; set; }

    public override string ToString() =>
        $"#{OrderId,-4} {CustomerName,-8} {Category,-12} Rs.{TotalAmount,9:N2}  {(IsDelivered ? "Delivered" : "Pending")}";
}

/// <summary>Records used as LINQ projection (Select) results.</summary>
public record CategoryReport(string Category, int OrderCount, decimal TotalRevenue, decimal AverageOrderValue);
public record CustomerSpend(string CustomerName, decimal TotalSpent);
public record DeliverySummary(int Delivered, int Pending, double DeliveryRatePercent);
