namespace LapShop.MVC.Areas.Admin.Controllers;

[Authorize(Roles =DefaultRoles.Admin)]
[Area(DefaultRoles.Admin)]
public class OrderController(ISalesInvoiceService salesInvoiceService) : Controller
{
	private readonly ISalesInvoiceService _salesInvoiceService = salesInvoiceService;

	public async Task<IActionResult> List(CancellationToken cancellationToken=default)
	{

		return View(await _salesInvoiceService.GetAll(cancellationToken));
	}
}
