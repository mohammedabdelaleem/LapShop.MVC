using static System.Net.Mime.MediaTypeNames;

namespace LapShop.MVC.Services;

public class ItemImagesService(
	AppDBContext context,
	IItemService itemService,
	IFileService fileService) : IItemImagesService
{
	private readonly AppDBContext _context = context;
	private readonly IItemService _itemService = itemService;
	private readonly IFileService _fileService = fileService;

	public async Task<List<TbItemImage>> GetImagesAsync(int itemId, CancellationToken cancellationToken=default)
	{
		return await _context.TbItemImages
			.Where(x=>x.ItemId == itemId)
			.OrderByDescending(x=>x.IsDefault)
			.ToListAsync(cancellationToken);
	}

	public async Task<int> SaveAsync(int itemId, string image, CancellationToken cancellationToken = default)
	{
		try
		{
			if (string.IsNullOrEmpty(image))
				return -1;

			var itemImage = new TbItemImage
			{
				ImageName = image,
				ItemId = itemId,
			};

			await _context.AddAsync(itemImage, cancellationToken);
			await _context.SaveChangesAsync(cancellationToken);
			return itemImage.Id;
		}
		catch (Exception e)
		{
			// log
			return -1;
		}
	}

	public async Task<bool> SaveAsync(int itemId, List<string> images, CancellationToken cancellationToken = default)
	{
		try
		{
			if (images == null || images.Count == 0) 
				return false;

			var itemImages = images.Select(i=> new TbItemImage
			{
				ImageName = i,
				ItemId = itemId,
			}).ToList();

			await _context.AddRangeAsync(itemImages, cancellationToken);
			await _context.SaveChangesAsync(cancellationToken);
			return true;
		}
		catch(Exception e) {
			// log
			return false;
		}
	}


	public async Task <TbItemImage> GetDefault(int itemId, CancellationToken cancellationToken = default)
		=>await _context.TbItemImages.Where(i=>i.IsDefault && i.ItemId == itemId).SingleOrDefaultAsync(cancellationToken);
	

		public async Task<bool> SetDefaultAsync(int imageId, int itemId, CancellationToken cancellationToken = default)
	{
		var images = await _context.TbItemImages
			.Where(i => i.ItemId == itemId)
			.ToListAsync(cancellationToken);

		foreach (var img in images)
			img.IsDefault = img.Id == imageId;

		// update Item's main image in one go
		await _itemService.UpdateItemMainImageNameAsync(itemId, images.First(i => i.Id == imageId).ImageName, cancellationToken);

		await _context.SaveChangesAsync(cancellationToken);
		return true;
	}


	public async Task<bool> DeleteAsync(int imageId, CancellationToken cancellationToken = default)
	{
		//  Find the image
		var img = await _context.TbItemImages
			.Where(x => x.Id == imageId)
			.SingleOrDefaultAsync(cancellationToken);

		if (img == null)
			return false;

		//  Delete the physical file safely
		try
		{
			_fileService.DeleteImage("Items", img.ImageName);
		}
		catch
		{
			// log the error but don't block DB deletion
		}

		var itemId = img.ItemId;
		var isDefault = img.IsDefault;

		//  Remove from DB
		_context.TbItemImages.Remove(img);
		await _context.SaveChangesAsync(cancellationToken);

		//  If the deleted image was default, assign another default
		if (isDefault)
		{
			var anotherImage = await _context.TbItemImages
				.Where(i => i.ItemId == itemId)
				.FirstOrDefaultAsync(cancellationToken);

			if (anotherImage != null)
			{
				anotherImage.IsDefault = true;

				// Update the item's main ImageName
				await _itemService.UpdateItemMainImageNameAsync(itemId, anotherImage.ImageName, cancellationToken);

				await _context.SaveChangesAsync(cancellationToken);
			}
			else
			{
				// No images left, clear item's ImageName
				var item = await _itemService.GetAsync(itemId, cancellationToken);
				item.ImageName = "x.png";  // //null;  // "x.png"
				await _context.SaveChangesAsync(cancellationToken);
			}
		}

		return true;
	}

	public async Task<bool> DeleteAllAsync(int itemId, CancellationToken cancellationToken = default)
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

}
