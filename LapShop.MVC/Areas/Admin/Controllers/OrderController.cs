using LapShop.MVC.Models;

namespace LapShop.MVC.Areas.Admin.Controllers;

[Authorize(Roles = DefaultRoles.Admin)]
[Area(DefaultRoles.Admin)]
public class OrderController(
	ISalesInvoiceService salesInvoiceService,
	ISalesInvoiceItemsService salesInvoiceItemsService
	) : Controller
{
	private readonly ISalesInvoiceService _salesInvoiceService = salesInvoiceService;
	private readonly ISalesInvoiceItemsService _salesInvoiceItemsService = salesInvoiceItemsService;

	public async Task<IActionResult> List(CancellationToken cancellationToken = default)
	{

		return View(await _salesInvoiceService.GetAllAsync(cancellationToken));
	}

	public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
	{
		//FullOrderVm model = new()
		//{
		//	SalesInvoice = await _salesInvoiceService.GetFromTblAsync(id, cancellationToken),
		//	SalesInvoiceItems = await _salesInvoiceItemsService.GetSalesInvoiceItemsForSalesInvoiceId(id, cancellationToken)
		//};


			// sales invoice - user - invoice items - items 
		return View(await _salesInvoiceService.GetFromTblAsync(id, cancellationToken));
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Details(TbSalesInvoice invoice, CancellationToken cancellationToken)
	{
		var invoiceDb = await _salesInvoiceService.GetFromTblAsync(invoice.Id, cancellationToken);

		invoiceDb.UserName = invoice.UserName;
		invoiceDb.Phone = invoice.Phone;
		invoiceDb.Address = invoice.Address;
		invoiceDb.City = invoice.City;

		if (invoice.DelivryManId != null) //carrier
		{
			invoiceDb.DelivryManId = invoice.DelivryManId;
		}

		if (invoice.TrackingNumber != null) 
		{
			invoiceDb.TrackingNumber = invoice.TrackingNumber;
		}

		await _salesInvoiceService.UpdateAsync(invoiceDb, cancellationToken);

		TempData["Updated"] = "Item has Updated Successfully";
		return RedirectToAction("Details", "Order", new { orderid = invoiceDb.Id, area = "Admin" });

	}

}
