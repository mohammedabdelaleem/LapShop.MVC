using LapShop.MVC.Models;
using Stripe;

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
		var fullInvoice = await _salesInvoiceService.GetFromTblAsync(id, cancellationToken);
		return View(fullInvoice);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> UpdatePickupDetails(TbSalesInvoice invoice, CancellationToken cancellationToken)
	{
		var invoiceDb = await _salesInvoiceService.GetFromTblAsync(invoice.Id, cancellationToken);
		invoice.Adapt(invoiceDb);

		#region manual mapping

		//invoiceDb.UserName = invoice.UserName;
		//invoiceDb.Phone = invoice.Phone;
		//invoiceDb.Address = invoice.Address;
		//invoiceDb.City = invoice.City;
		//invoiceDb.PaymentStatus = invoice.PaymentStatus;
		//invoiceDb.DelivryManId = invoice.DelivryManId;

		//if (invoice.DelivryManId != null) //carrier
		//{
		//	invoiceDb.DelivryManId = invoice.DelivryManId;
		//}

		//if (invoice.TrackingNumber != null)
		//{
		//	invoiceDb.TrackingNumber = invoice.TrackingNumber;
		//}

		#endregion

		#region Don't use mapster 
		// unless you ignore overwrite your childern


		//* When you do this using Mapster
		//, it maps the posted model onto your tracked entity.
		// But the posted model (invoice) comes from the form — and it does not contain navigation properties / children (TbSalesInvoiceItems).
		// So Mapster overwrites invoiceDb.TbSalesInvoiceItems with null or an empty collection → EF thinks:

		//“All children were removed → relationship broken → throw exception because FK not nullable.”


		#endregion

		await _salesInvoiceService.CompleteAsync(invoiceDb, cancellationToken);

		TempData["success"] = "Item has Updated Successfully";
		return RedirectToAction("Details", "Order", new { id = invoiceDb.Id });

	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> StartProcessing(TbSalesInvoice invoice, CancellationToken cancellationToken)
	{
		await _salesInvoiceService.UpdateSalesInvoiceStatusAsync(invoice.Id, Status.Proccessing, null, cancellationToken);

		TempData["success"] = "Item Status Updated Successfully";
		return RedirectToAction("Details", "Order", new { id = invoice.Id });
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> StartShipping(TbSalesInvoice invoice, CancellationToken cancellationToken)
	{
		var invoiceDb = await _salesInvoiceService.GetFromTblAsync(invoice.Id, cancellationToken);

		invoiceDb.OrderStatus = Status.Shipped;
		invoiceDb.ShippingDate = DateTime.UtcNow;

		invoiceDb.TrackingNumber = invoice.TrackingNumber;
		invoiceDb.DelivryManId =invoice.DelivryManId;

		await _salesInvoiceService.CompleteAsync(invoiceDb);

		TempData["success"] = "Order has Shipped Successfully";
		return RedirectToAction("Details", "Order", new { id = invoice.Id });
	}



	// refuned order
	[HttpPost]
	[ValidateAntiForgeryToken] 
	public async Task<IActionResult> CancelOrder(TbSalesInvoice invoice, CancellationToken cancellationToken)
	{
		var invoiceDb = await _salesInvoiceService.GetFromTblAsync(invoice.Id, cancellationToken);

		if (invoiceDb.PaymentStatus == Status.Approve) // user give us order's money then we need to refund 
		{

			var option = new RefundCreateOptions
			{
				Reason = RefundReasons.RequestedByCustomer,
				PaymentIntent = invoiceDb.PaymentIntentId
			};

			var service = new RefundService();
			Refund refund = service.Create(option);

			await _salesInvoiceService.UpdateSalesInvoiceStatusAsync(invoiceDb.Id, Status.Cancelled, Status.Refund, cancellationToken);

		}
		else
		{
			await _salesInvoiceService.UpdateSalesInvoiceStatusAsync(invoiceDb.Id, Status.Cancelled, Status.Cancelled, cancellationToken);
		}

		TempData["success"] = "Order has Cancelled Successfully";
		return RedirectToAction("Details", "Order", new { id = invoiceDb.Id });
	}
}
