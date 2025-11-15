namespace LapShop.MVC.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]
public class ItemController(
	IItemService itemService,
	ICategoryService categoryService,
	IItemTypeService itemTypeService,
	IItemImagesService itemImagesService,
	IOsService osService,
	IFileService fileService
	) : Controller
{
	private readonly IItemService _itemService = itemService;
	private readonly ICategoryService _categoryService = categoryService;
	private readonly IItemTypeService _itemTypeService = itemTypeService;
	private readonly IItemImagesService _itemImagesService = itemImagesService;
	private readonly IOsService _osService = osService;
	private readonly IFileService _fileService = fileService;

	public async Task<IActionResult> List(CancellationToken cancellationToken = default)
	{
		ViewBag.Categories = await _categoryService.GetAllInShortAsync(cancellationToken: cancellationToken);
		ViewBag.ItemTypes = await _itemTypeService.GetAllInShortAsync(cancellationToken);

		// Save selected values to ViewData or ViewBag
		ViewBag.SelectedCategoryId = null;
		ViewBag.SelectedItemTypeId = null;

		List<ItemResponse> result = await _itemService.GetAllItemsDataAsync(size: 100, cancellationToken: cancellationToken);

		return View(result);
	}

	public async Task<IActionResult> Search(int? categoryId, int? itemTypeId, CancellationToken cancellationToken = default)
	{
		ViewBag.Categories = await _categoryService.GetAllInShortAsync(cancellationToken: cancellationToken);
		ViewBag.ItemTypes = await _itemTypeService.GetAllInShortAsync(cancellationToken);


		// Save selected values to ViewData or ViewBag
		ViewBag.SelectedCategoryId = (categoryId.HasValue) ? categoryId : null;
		ViewBag.SelectedItemTypeId = (itemTypeId.HasValue) ? itemTypeId : null;

		var result = await _itemService.GetAllItemsDataAsync(categoryId, itemTypeId, cancellationToken: cancellationToken);
		return View(nameof(List), result);
	}

	// as we know , add or edit 
	// add with no id 
	// edit with selected id 
	public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken = default)
	{

		ViewBag.Categories = await _categoryService.GetAllInShortAsync(cancellationToken: cancellationToken);
		ViewBag.ItemTypes = await _itemTypeService.GetAllInShortAsync(cancellationToken);
		ViewBag.Os = await _osService.GetAllInShortAsync(cancellationToken);

		if (id == null)
		{
			//add new  
			return View(nameof(Edit), new TbItem());

			//return View(); // instead of send new obj // razor view will do it 
		}
		else
		{
			//edit 
			var item = await _itemService.GetAsync(id!.Value, cancellationToken);
			return View(nameof(Edit), item);
		}
	}


	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Save(TbItem item, IFormFile? file, CancellationToken cancellationToken = default)
	{

		if (!ModelState.IsValid)
		{
			ViewBag.Categories = await _categoryService.GetAllInShortAsync(cancellationToken: cancellationToken);
			ViewBag.ItemTypes = await _itemTypeService.GetAllInShortAsync(cancellationToken);
			ViewBag.Os = await _osService.GetAllInShortAsync(cancellationToken);

			return View(nameof(Edit), item);
		}


		if (item.Id == 0)
		{
			if (file != null)
			{
				item.ImageName = await _fileService.UploadImageAsync(file, "Items", item.ImageName, cancellationToken);

			}
			else
			{
				item.ImageName = "x.png";
			}

			await _itemService.AddAsync(item, cancellationToken);
			TempData["success"] = "Item Has Created Successfuly";
		}
		else
		{
			if (file != null)
			{
				item.ImageName = await _fileService.UploadImageAsync(file, "Items", item.ImageName, cancellationToken);
			}
			else
			{
				item.ImageName = await _itemService.GetImageFileAsync(item.Id, cancellationToken);
			}

			await _itemService.UpdateAsync(item.Id, item, cancellationToken);
			TempData["success"] = "Item Has Updated Successfuly";

		}

		// add image to TbItemImage 
		//// set Default Image 
		int imageId = await _itemImagesService.SaveAsync(item.Id, item.ImageName, cancellationToken);
		await _itemImagesService.SetDefaultAsync(imageId, item.Id, cancellationToken);

		return RedirectToAction(nameof(List));

	}

	#region normal delete

	//public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
	//{

	//	await _itemService.DeleteAsync(id, cancellationToken);
	//	TempData["success"] = "Item Has Deleted Successfuly";
	//	return RedirectToAction(nameof(List));
	//}

	#endregion


	#region delete using sweet alert	

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
	{
		bool successed = await _itemService.DeleteAsync(id, cancellationToken);

		if (successed)
		
			return Json(new {success =  true, message = "Item Deleted Successfully"});
		

		return Json(new { success = false, message = "Error While Deleting The Item" });

	}
	
	#endregion

}
