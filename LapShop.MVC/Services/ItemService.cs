

using static System.Net.Mime.MediaTypeNames;
using System.Threading;

namespace LapShop.MVC.Services;

public class ItemService(AppDBContext context) : IItemService
{
	private readonly AppDBContext _context = context;

	public async Task<List<TbItem>> GetAllAsync(CancellationToken cancellationToken = default)
			=> await _context.TbItems.Where(x => x.CurrentState != 0).ToListAsync(cancellationToken);

	public async Task<List<ItemResponse>> GetAllItemsDataAsync(int? categoryId = null, int? itemTypeId = null, int size = 10,  CancellationToken cancellationToken = default)
	{

		return await _context.VwItems
				 .Where(i =>
							(categoryId == null || categoryId == 0 || i.CategoryId == categoryId) &&
							(itemTypeId == null || itemTypeId == 0 || i.ItemTypeId == itemTypeId) &&
							i.CurrentState == 1
					)
				.OrderByDescending(x=>x.CreatedDate)
				.Take(size)
				.ProjectToType<ItemResponse>()
				.ToListAsync(cancellationToken);
	}

	public async Task<List<ItemResponse>> GetRelatedItems(int itemId, int size = 10, CancellationToken cancellationToken = default)
	{
		var item = await GetAsync(itemId, cancellationToken);

		return await _context.VwItems
			.Where(x=>
						(x.SalesPrice >= item!.SalesPrice-100 && x.SalesPrice <= item.SalesPrice + 100) 
						&& 
						 x.CurrentState ==1		
				  )
			.ProjectToType<ItemResponse>()
			.Take(size)
			.ToListAsync(cancellationToken);
	}
	public async Task<ItemResponse?> GetItemResponseAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.VwItems
		.Where(x => x.ItemId == id && x.CurrentState != 0)
		.ProjectToType<ItemResponse>()
		.FirstOrDefaultAsync(cancellationToken);

	public async Task<TbItem?> GetAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.TbItems
		.FirstOrDefaultAsync(x => x.ItemId == id && x.CurrentState != 0,cancellationToken);

	public async Task AddAsync(TbItem item, CancellationToken cancellationToken)
	{
		item.CreatedDate = DateTime.Now;
		item.CreatedBy = "1";

		await _context.TbItems.AddAsync(item, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

	}

	public async Task<bool> UpdateAsync(int itemId, TbItem updateditem, CancellationToken cancellationToken)
	{
		if (updateditem == null || itemId != updateditem.ItemId )
			return false;

		var itemDB = await GetAsync(itemId, cancellationToken);

		updateditem.Adapt(itemDB);

		itemDB!.UpdatedDate = DateTime.UtcNow;
		itemDB.UpdatedBy = "1";
		//_context.Entry(itemDB).State = EntityState.Modified;

		if (itemDB.ImageName == null)
			itemDB.ImageName = string.Empty;

		await _context.SaveChangesAsync(cancellationToken);
		return true;
	}


	public async Task<bool> SaveAsync(TbItem item,string userId, CancellationToken cancellationToken=default)
	{
		try
		{
			if (item.ItemId == 0)
			{
				item.CurrentState = 1;
				item.CreatedBy = userId;
				item.CreatedDate = DateTime.UtcNow;
				await _context.TbItems.AddAsync(item, cancellationToken);
			}
			else
			{
			
				if(await GetAsync(item.ItemId, cancellationToken) is not { } itemDB)
					return false;

				item.Adapt(itemDB);

				// Set metadata AFTER mapping to avoid overwriting
				itemDB.UpdatedBy = userId;
				itemDB.UpdatedDate = DateTime.UtcNow;
			}
			await _context.SaveChangesAsync( cancellationToken);
			return true;
		}
		catch
		{
			// ToDo:log
			return false;
		}
	}


	public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var model = await GetAsync(id, cancellationToken);
		model!.CurrentState = 0;
		
		await _context.SaveChangesAsync(cancellationToken);
		return true;
	}

	public async Task<string> GetImageFileAsync(int itemId, CancellationToken cancellationToken)
	{
		var item = await GetAsync(itemId, cancellationToken);

		return (item != null && !string.IsNullOrEmpty(item.ImageName)) ?
					 item.ImageName : "x.png";

	}

	public async Task UpdateItemMainImageNameAsync(int itemId, string imageName, CancellationToken cancellationToken=default)
	{
		var item = await GetAsync(itemId, cancellationToken);
		item.ImageName = imageName; // choosen image
	}
}
