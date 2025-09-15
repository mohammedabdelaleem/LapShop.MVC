namespace LapShop.MVC.Services;

public class SalesInvoiceService(AppDBContext context , 
	ISalesInvoiceItemsService salesInvoiceItemsService
	) : ISalesInvoiceService
{
	private readonly AppDBContext _context = context;
	private readonly ISalesInvoiceItemsService _salesInvoiceItemsService = salesInvoiceItemsService;

	public  async Task<List<VwSalesInvoice>> GetAllAsync(CancellationToken cancellationToken=default)
		=>await _context.VwSalesInvoices
		.OrderByDescending(x=>x.InvoiceDate)
		.ToListAsync(cancellationToken);

	public async Task<List<VwSalesInvoice>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default)
		=>await _context.VwSalesInvoices
			.Where(i => i.UserId == userId)
			.OrderByDescending(i => i.InvoiceDate)
			.ToListAsync(cancellationToken);

	public async Task<VwSalesInvoice> GetFromVwAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.VwSalesInvoices.
			 FirstOrDefaultAsync(x=>x.InvoiceId == id,cancellationToken);

	public async Task<TbSalesInvoice?> GetFromTblAsync(int id, CancellationToken cancellationToken = default)
	{
		return await _context.TbSalesInvoices
			.Include(x=>x.User)
			.Include(i => i.TbSalesInvoiceItems)
			.ThenInclude(item => item.Item)
			.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
	}
	public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var invoice = await GetFromTblAsync(id,cancellationToken);
		if (invoice != null) 
			{ 
			    _context.Remove(invoice);
				await _context.SaveChangesAsync(cancellationToken);
				return true;
			}

			return false;

	}

	public async Task<bool> SaveAsync(
		TbSalesInvoice salesInvoiceObj,
		List<TbSalesInvoiceItem> lstSalesInvoiceItems,
		bool isNew,
		string userId,
		CancellationToken cancellationToken = default)
	{
		if (lstSalesInvoiceItems == null || lstSalesInvoiceItems.Count == 0)
			throw new ArgumentException("Invoice must have at least one item.", nameof(lstSalesInvoiceItems));

		if (string.IsNullOrWhiteSpace(userId))
			throw new ArgumentException("User ID is required.", nameof(userId));

		await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

		try
		{
			salesInvoiceObj.CurrentState = 1;

			if (isNew)
			{
				salesInvoiceObj.CreatedBy = userId; // Or Guid.Parse(userId) if property type is Guid
				salesInvoiceObj.CreatedDate = DateTime.UtcNow;
				await _context.TbSalesInvoices.AddAsync(salesInvoiceObj, cancellationToken);
			}
			else
			{
				salesInvoiceObj.UpdatedBy = userId;
				salesInvoiceObj.UpdatedDate = DateTime.UtcNow;
				_context.TbSalesInvoices.Update(salesInvoiceObj);
			}


			await _context.SaveChangesAsync(cancellationToken);

			await _salesInvoiceItemsService.SaveAsync(lstSalesInvoiceItems, salesInvoiceObj.Id, true, cancellationToken);

			await transaction.CommitAsync(cancellationToken);


			return true;
		}
		catch (Exception ex)
		{
			await transaction.RollbackAsync(cancellationToken);
			throw new InvalidOperationException("Failed to save sales invoice.", ex);
		}
	}
	public async Task<bool> CompleteAsync(TbSalesInvoice invoice, CancellationToken cancellationToken = default)
	{
		//_context.TbSalesInvoices.Update(invoice);

		return await _context.SaveChangesAsync(cancellationToken) > 0;
	}

	public async Task<bool> UpdateSalesInvoiceStatusAsync(int InvoiceId, string newStatus, string paymentStatus, CancellationToken cancellationToken = default)
	{

		if (await GetFromTblAsync(InvoiceId, cancellationToken) is { } invoice)
		{
			invoice.OrderStatus = newStatus;
			if (paymentStatus != null)
			{
				invoice.PaymentStatus = paymentStatus;
				invoice.PaymentDate = DateTime.UtcNow;
			}

			await _context.SaveChangesAsync(cancellationToken);

			return true;
		}

		return false;

	}

	public async Task<bool> UpdateSalesInvoiceSessionAsync(int InvoiceId,string? sessionsId=default, string? paymentIntentId=default, CancellationToken cancellationToken=default)
	{

		if (await GetFromTblAsync(InvoiceId, cancellationToken) is { } invoice)
		{
			if(sessionsId != null)
			invoice.SessionId = sessionsId;

			if (paymentIntentId != null)
				invoice.PaymentIntentId =  paymentIntentId;

			await _context.SaveChangesAsync(cancellationToken);
			return true;
		}

		return false;
	}

	public decimal CalculateTotalAmount(List<TbSalesInvoiceItem> lstItems)
	{
		if (lstItems == null || !lstItems.Any())
			return 0m;

		return lstItems.Sum(x => x.Qty * x.InvoicePrice);
	}



}
