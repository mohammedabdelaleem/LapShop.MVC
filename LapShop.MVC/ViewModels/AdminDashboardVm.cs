namespace LapShop.MVC.ViewModels;

// Read-only figures for the admin dashboard. Every value is counted from existing data; nothing is estimated.
public class AdminDashboardVm
{
	public int ProductCount { get; set; }
	public int CategoryCount { get; set; }
	public int OrderCount { get; set; }
	public int PendingOrderCount { get; set; }
	public int MemberCount { get; set; }
	public int ProductsWithoutPhoto { get; set; }

	public List<VwSalesInvoice> RecentOrders { get; set; } = [];
	public List<DashboardCount> ProductsByCategory { get; set; } = [];
	public List<DashboardCount> OrdersByStatus { get; set; } = [];
}

public record DashboardCount(string Label, int Count);
