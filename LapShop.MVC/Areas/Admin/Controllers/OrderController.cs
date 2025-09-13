namespace LapShop.MVC.Areas.Admin.Controllers;

[Authorize(Roles =DefaultRoles.Admin)]
[Area(DefaultRoles.Admin)]
public class OrderController(
	ISalesInvoiceService salesInvoiceService,
	ISalesInvoiceItemsService salesInvoiceItemsService
	) : Controller
{
	private readonly ISalesInvoiceService _salesInvoiceService = salesInvoiceService;
	private readonly ISalesInvoiceItemsService _salesInvoiceItemsService = salesInvoiceItemsService;

	public async Task<IActionResult> List(CancellationToken cancellationToken=default)
	{

		return View(await _salesInvoiceService.GetAllAsync(cancellationToken));
	}

	public async Task<IActionResult> Details(int id , CancellationToken cancellationToken = default)
	{
		FullOrderVm model = new()
		{
			SalesInvoiceVm = await _salesInvoiceService.GetFromVwAsync(id, cancellationToken),
			SalesInvoiceItems = await _salesInvoiceItemsService.GetSalesInvoiceItemsForSalesInvoiceId(id, cancellationToken)
		};
	
	return View(model);
	}
}
