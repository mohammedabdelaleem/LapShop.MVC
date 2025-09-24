

using static System.Net.Mime.MediaTypeNames;
using System.Threading;

namespace LapShop.MVC.Services;

public class ItemService(AppDBContext context,
	IFileService fileService
	 ) : IItemService
{
	private readonly AppDBContext _context = context;
	private readonly IFileService _fileService = fileService;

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

	public async Task<List<ItemResponse>> GetRelatedItems(
	int itemId,
	int priceRangeMin = 100,
	int priceRangeMax = 500,
	int size = 10,
	CancellationToken cancellationToken = default)
	{
		var item = await GetAsync(itemId, cancellationToken);
		if (item == null) return [];

		// Define dynamic price range based on current item's price
		var minPrice = (int)item.SalesPrice - priceRangeMin;
		var maxPrice = (int)item.SalesPrice + priceRangeMax;

		return await _context.VwItems
			.Where(x =>
				x.SalesPrice >= minPrice &&
				x.SalesPrice <= maxPrice &&
				x.Id != itemId &&
				x.CategoryId == item.CategoryId &&
				x.CurrentState == 1
			)
			.OrderBy(x => Guid.NewGuid()) // randomize related items
			.ProjectToType<ItemResponse>()
			.Take(size)
			.ToListAsync(cancellationToken);
	}

	public async Task<List<ItemResponse>> GetLatestItems(
		int size=15,
		CancellationToken cancellationToken = default)
				=> await _context.VwItems
						.Where(x => x.CurrentState == 1) 
						.OrderByDescending(x => x.CreatedDate)
						.Take(size)
						.ProjectToType<ItemResponse>()
						.ToListAsync(cancellationToken);
	

	public async Task<ItemResponse?> GetItemResponseAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.VwItems
		.Where(x => x.Id == id && x.CurrentState != 0)
		.ProjectToType<ItemResponse>()
		.FirstOrDefaultAsync(cancellationToken);

	public async Task<TbItem?> GetAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.TbItems
		.FirstOrDefaultAsync(x => x.Id == id && x.CurrentState != 0,cancellationToken);

	public async Task AddAsync(TbItem item, CancellationToken cancellationToken)
	{
		item.CreatedDate = DateTime.Now;
		item.CreatedBy = "1";

		await _context.TbItems.AddAsync(item, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

	}

	public async Task<bool> UpdateAsync(int itemId, TbItem updateditem, CancellationToken cancellationToken)
	{
		if (updateditem == null || itemId != updateditem.Id )
			return false;

		var itemDB = await GetAsync(itemId, cancellationToken);

		updateditem.Adapt(itemDB);

		itemDB!.UpdatedDate = DateTime.UtcNow;
		itemDB.UpdatedBy = "1";

		if (itemDB.ImageName == null)
			itemDB.ImageName = string.Empty;

		await _context.SaveChangesAsync(cancellationToken);
		return true;
	}


	public async Task<bool> SaveAsync(TbItem item,string userId, CancellationToken cancellationToken=default)
	{
		try
		{
			if (item.Id == 0)
			{
				item.CurrentState = 1;
				item.CreatedBy = userId;
				item.CreatedDate = DateTime.UtcNow;
				await _context.TbItems.AddAsync(item, cancellationToken);
			}
			else
			{
			
				if(await GetAsync(item.Id, cancellationToken) is not { } itemDB)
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


		// delete all images for it 
		await DeleteAllImagesForItemIdAsync(id, cancellationToken);

		await _context.SaveChangesAsync(cancellationToken);
		return true;
	}

	public async Task<bool> DeleteAllImagesForItemIdAsync(int itemId, CancellationToken cancellationToken = default)
	{
		var itemImages = await _context.TbItemImages
			.Where(x => x.ItemId == itemId)
			.ToListAsync(cancellationToken);

		if (!itemImages.Any())
			return true;

		// delete files first 
		foreach (var img in itemImages)
		{
			try
			{
				_fileService.DeleteImage("Items", img.ImageName);
			}
			catch (Exception ex)
			{
				// log ex here, but don’t block execution
			}
		}

		// delete from db
		_context.TbItemImages.RemoveRange(itemImages);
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
