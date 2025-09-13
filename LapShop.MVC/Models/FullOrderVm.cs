namespace LapShop.MVC.Models;

public class FullOrderVm
{
	public TbSalesInvoice SalesInvoice { get; set; }
	public List<TbSalesInvoiceItem> SalesInvoiceItems { get; set; } = [];

}
