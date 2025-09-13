
using LapShop.MVC.Persistance;

namespace LapShop.MVC.Services;
// don't forget 
	// order : sales Invoice
	// order details : sales Invoice items

public class SalesInvoiceItemsService(AppDBContext context) : ISalesInvoiceItemsService
{
	private readonly AppDBContext _context = context;

	public async Task<List<TbSalesInvoiceItem>> GetSalesInvoiceItemsForSalesInvoiceId(int id, CancellationToken	cancellationToken=default)
			=>await _context.TbSalesInvoiceItems
				.Include(x=>x.Item)
				.Where(x=>x.InvoiceId == id)
				.ToListAsync(cancellationToken);


	// dealing With 2 Lists
	public async Task<bool> SaveAsync(IList<TbSalesInvoiceItem> items, int salesInvoiceId, bool isNew, CancellationToken cancellationToken = default)
	{
		// get those which sales invoice id = comming sales invoice 
		List<TbSalesInvoiceItem> dbSalesInvoiceItems =
			await GetSalesInvoiceItemsForSalesInvoiceId(salesInvoiceId, cancellationToken);



		foreach (var newItem in items)
		{
			var existingItemDb = await _context.TbSalesInvoiceItems
						   .Where(x => x.Id == newItem.Id)
						   .FirstOrDefaultAsync(cancellationToken);

			if (existingItemDb != null)
			{
				newItem.Adapt(existingItemDb);

				// Make sure IDs are not overridden
				existingItemDb.InvoiceId = salesInvoiceId;
				//existingItemDb.Id = existingItemDb.Id; // keep primary key ====> mapster

				//_context.Update(existingItemDb);
				/*
				 
				    When you load an entity via EF Core (FirstOrDefaultAsync), it’s already being tracked.
					After Adapt, EF knows it’s modified, so you don’t need to call _context.Update(existingItemDb).
					⚠️ Calling Update can mark all properties as modified, even those that didn’t change.
                    Remove it, unless you’re working with detached entities. 

				 * */
			}
			else
			{
				newItem.InvoiceId = salesInvoiceId;
			await	_context.TbSalesInvoiceItems.AddAsync(newItem, cancellationToken);
			}
		}


		// Delete missing items
		foreach (var dbItem in dbSalesInvoiceItems)
		{
			if (!items.Any(x => x.Id == dbItem.Id))
			{
				_context.TbSalesInvoiceItems.Remove(dbItem);
			}
		}

		await _context.SaveChangesAsync(cancellationToken);
		return true;
	}
}
