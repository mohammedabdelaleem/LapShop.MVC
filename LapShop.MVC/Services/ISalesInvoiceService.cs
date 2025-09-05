namespace LapShop.MVC.Services;

public interface ISalesInvoiceService
{
	 Task<List<VwSalesInvoice>> GetAll(CancellationToken cancellationToken = default);

	 Task<TbSalesInvoice?> Get(int id, CancellationToken cancellationToken = default);

	public Task<bool> SaveAsync(TbSalesInvoice Item, List<TbSalesInvoiceItem> lstItems, bool isNew, string userId, CancellationToken cancellationToken = default);

	 Task<bool> Delete(int id, CancellationToken cancellationToken = default);
	decimal CalculateTotalAmount(List<TbSalesInvoiceItem> lstItems);

	Task<List<TbSalesInvoice>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default);
	Task<TbSalesInvoice?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

}
