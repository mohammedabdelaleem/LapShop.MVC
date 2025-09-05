namespace LapShop.MVC.Services;

public interface ISalesInvoiceItemsService
{
	public Task<List<TbSalesInvoiceItem>> GetSalesInvoiceItemsForSalesInvoiceId(int id, CancellationToken cancellationToken = default);

	public Task<bool> SaveAsync(IList<TbSalesInvoiceItem> Items, int salesInvoiceId, bool isNew, CancellationToken cancellationToken = default);
}
