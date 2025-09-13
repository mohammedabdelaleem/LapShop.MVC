namespace LapShop.MVC.Services;

public interface ISalesInvoiceService
{
	 Task<List<VwSalesInvoice>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<List<VwSalesInvoice>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default);

	Task<VwSalesInvoice?> GetFromVwAsync(int id, CancellationToken cancellationToken = default);
	Task<TbSalesInvoice?> GetFromTblAsync(int id, CancellationToken cancellationToken = default);

	 Task<bool> SaveAsync(TbSalesInvoice Item, List<TbSalesInvoiceItem> lstItems, bool isNew, string userId, CancellationToken cancellationToken = default);
	Task<bool> UpdateAsync(TbSalesInvoice invoice, CancellationToken cancellationToken = default);
	Task<bool> UpdateSalesInvoiceStatusAsync(int InvoiceId, string statusId, string paymentStatus, CancellationToken cancellationToken = default);
	Task<bool> UpdateSalesInvoiceSessionAsync(int InvoiceId, string? sessionsId = default, string? paymentIntentId = default, CancellationToken cancellationToken = default);
	Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
	decimal CalculateTotalAmount(List<TbSalesInvoiceItem> lstItems);


}
