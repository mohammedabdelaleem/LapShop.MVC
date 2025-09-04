
using LapShop.MVC.Persistance;
using System.Threading.Tasks;

namespace LapShop.MVC.Services;

public class SalesInvoiceService(AppDBContext context , 
	ISalesInvoiceItemsService salesInvoiceItemsService
	) : ISalesInvoiceService
{
	private readonly AppDBContext _context = context;
	private readonly ISalesInvoiceItemsService _salesInvoiceItemsService = salesInvoiceItemsService;

	public  async Task<List<VwSalesInvoice>> GetAll(CancellationToken cancellationToken=default)=>await _context.VwSalesInvoices.ToListAsync(cancellationToken);

	public async Task<TbSalesInvoice?> Get(int id, CancellationToken cancellationToken = default)=> await _context.TbSalesInvoices.Where(x => x.InvoiceId == id).SingleOrDefaultAsync(cancellationToken);

	public async Task<bool> Delete(int id, CancellationToken cancellationToken = default)
	{
		var invoice = await Get(id,cancellationToken);
		if (invoice != null) 
			{ 
			    _context.Remove(invoice);
				await _context.SaveChangesAsync(cancellationToken);
				return true;
			}

			return false;

	}

	public async Task<bool> Save(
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

			await _salesInvoiceItemsService.Save(lstSalesInvoiceItems, salesInvoiceObj.InvoiceId, true, cancellationToken);

			await transaction.CommitAsync(cancellationToken);


			return true;
		}
		catch (Exception ex)
		{
			await transaction.RollbackAsync(cancellationToken);
			throw new InvalidOperationException("Failed to save sales invoice.", ex);
		}
	}


	public decimal CalculateTotalAmount(List<TbSalesInvoiceItem> lstItems)
	{
		if (lstItems == null || !lstItems.Any())
			return 0m;

		return lstItems.Sum(x => x.Qty * x.InvoicePrice);
	}
	public async Task<List<TbSalesInvoice>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default)
	{
		return await _context.TbSalesInvoices
			.Include(i => i.TbSalesInvoiceItems)
			.Where(i => i.UserId == userId)
			.OrderByDescending(i => i.InvoiceDate)
			.ToListAsync(cancellationToken);
	}

	public async Task<TbSalesInvoice?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
	{
		return await _context.TbSalesInvoices
			.Include(i => i.TbSalesInvoiceItems)
			.ThenInclude(item => item.Item) // include navigation if you have it
			.FirstOrDefaultAsync(i => i.InvoiceId == id, cancellationToken);
	}


}
