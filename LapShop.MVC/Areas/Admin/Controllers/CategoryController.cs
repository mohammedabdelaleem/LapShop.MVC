namespace LapShop.MVC.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]
public class CategoryController(
	ICategoryService categoryService,
	IFileService fileService) : Controller
{
	private readonly ICategoryService _categoryService = categoryService;
	private readonly IFileService _fileService = fileService;

	[HttpGet]
	public async Task<IActionResult> List(CancellationToken cancellationToken = default)
	{
		var categories = await _categoryService.GetAllAsync(cancellationToken);
		return View(nameof(List), categories);
	}

	[HttpGet]
	public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken = default)
	{
		if (id == null)
		{
			//add new  
			return View(nameof(Edit), new TbCategory());
		}
		else
		{
			//edit 
			var category = await _categoryService.GetAsync(id!.Value, cancellationToken);
			return View(nameof(Edit), category);
		}

	}


	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Save(TbCategory category, IFormFile? file, CancellationToken cancellationToken = default)
	{
		if (!ModelState.IsValid)
		{
			return View(nameof(Edit), category);
		}

		if (category.Id == 0)
		{
			//add new 

			if (file != null)
			{
				category.ImageName = await _fileService.UploadImageAsync(file, "Categories",category.ImageName, cancellationToken);
			}
			else
			{
				category.ImageName = "x.png";
			}

			await _categoryService.AddAsync(category, cancellationToken);
			TempData["success"] = "Category Has Created Successfuly";

		}

		else
		{
			//edit 
			if (file != null)
			{
				category.ImageName = await _fileService.UploadImageAsync(file, "Categories", category.ImageName, cancellationToken);
			}
			else
			{
				category.ImageName = await _categoryService.GetImageFileAsync(category.Id, cancellationToken);
			}
			await _categoryService.UpdateAsync(category.Id, category, cancellationToken);
			TempData["success"] = "Category Has Updated Successfuly";

		}

		return RedirectToAction(nameof(List));
	}

	public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
	{
		var result = await _categoryService.DeleteAsync(id, cancellationToken);
		TempData["success"] = "Category Has Deleted Successfuly";

		return RedirectToAction(nameof(List));
	}


}
