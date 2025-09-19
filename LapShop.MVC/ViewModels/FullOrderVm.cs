namespace LapShop.MVC.ViewModels;

public class FullOrderVm
{
	public TbSalesInvoice SalesInvoice { get; set; }
	public List<TbSalesInvoiceItem> SalesInvoiceItems { get; set; } = [];

}
