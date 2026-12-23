namespace LapShop.MVC.Area.Admin.Controllers
{
	[Area(DefaultRoles.Admin)]
	[Authorize(Roles = DefaultRoles.Admin)]
	public class HomeController(
		IItemService itemService,
		ICategoryService categoryService,
		ISalesInvoiceService salesInvoiceService,
		UserManager<ApplicationUser> userManager) : Controller
	{
		private readonly IItemService _itemService = itemService;
		private readonly ICategoryService _categoryService = categoryService;
		private readonly ISalesInvoiceService _salesInvoiceService = salesInvoiceService;
		private readonly UserManager<ApplicationUser> _userManager = userManager;

		// Dashboard figures come only from existing read methods; this action changes no data.
		public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
		{
			// Same source as the storefront: active products from VwItems.
			var products = await _itemService.GetAllItemsDataAsync(size: int.MaxValue, cancellationToken: cancellationToken);
			var categories = await _categoryService.GetAllAsync(cancellationToken);
			var orders = await _salesInvoiceService.GetAllAsync(cancellationToken); // newest first
			var members = await _userManager.GetUsersInRoleAsync(DefaultRoles.Member);

			var model = new AdminDashboardVm
			{
				ProductCount = products.Count,
				CategoryCount = categories.Count,
				OrderCount = orders.Count,
				PendingOrderCount = orders.Count(o => o.OrderStatus == Status.Pending),
				MemberCount = members.Count,
				ProductsWithoutPhoto = products.Count(p => string.IsNullOrEmpty(p.ImageName) || p.ImageName == "x.png"),
				RecentOrders = orders.Take(5).ToList(),
				ProductsByCategory = categories
					.Select(c => new DashboardCount(c.CategoryName, products.Count(p => p.CategoryName == c.CategoryName)))
					.OrderByDescending(x => x.Count).ThenBy(x => x.Label)
					.ToList(),
				OrdersByStatus = orders
					.GroupBy(o => string.IsNullOrEmpty(o.OrderStatus) ? "Unknown" : o.OrderStatus)
					.Select(g => new DashboardCount(g.Key, g.Count()))
					.OrderByDescending(x => x.Count)
					.ToList()
			};

			return View(model);
		}

		public IActionResult Error()
		{
			return View();
		}
	}
}
