namespace LapShop.MVC.Models;

public class FullOrderVm
{
	public VwSalesInvoice SalesInvoiceVm { get; set; }
	public List<TbSalesInvoiceItem> SalesInvoiceItems { get; set; } = [];

}
