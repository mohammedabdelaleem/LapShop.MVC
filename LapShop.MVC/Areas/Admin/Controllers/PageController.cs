namespace LapShop.MVC.Areas.Admin.Controllers;


[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]
public class PageController(
	IPageService pageService,
	IFileService fileService) : Controller
{
	private readonly IPageService _pageService = pageService;
	private readonly IFileService _fileService = fileService;

	[HttpGet]
	public async Task<IActionResult> List(CancellationToken cancellationToken = default)
	{
		var pages = await _pageService.GetAllAsync(cancellationToken);
		return View(pages);
	}

	[HttpGet]
	public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
	{
		var result = await _pageService.GetAsync(id, cancellationToken);
		return View(result);
	}

	[HttpGet]
	public async Task<IActionResult> Edit(int? id , CancellationToken cancellationToken=default)
	{
		if (id == null)
		{
			return View(new TbPage());
		}else
		{
			var page = await _pageService.GetAsync(id!.Value, cancellationToken);
			return View(page);
		}
	}


	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Save(TbPage page, IFormFile? file, CancellationToken cancellationToken = default)
	{
		if (!ModelState.IsValid)
		{
			return View(nameof(Edit), page);
		}


		if(page.Id == 0)
		{
			if (file != null)
			{
				page.ImageName = await _fileService.UploadImageAsync(file, "Pages",page.ImageName, cancellationToken);
			}
			else
			{
				page.ImageName = "x.png";
			}
			TempData["success"] = "Item Has Created Successfuly"; // we can set this after saving into db
		}
		else
		{
			if (file != null)
			{
				page.ImageName = await _fileService.UploadImageAsync(file, "Pages", page.ImageName, cancellationToken);
			}
			else
			{
				page.ImageName = await _pageService.GetImageFileAsync(page.Id, cancellationToken);
			}
			TempData["success"] = "Item Has Updated Successfuly";
		}
		await _pageService.SaveAsync(page, this.User.GetUserId(), cancellationToken);
		return RedirectToAction(nameof(List));
	}


	[HttpGet]
	public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
	{
		await _pageService.DeleteAsync(id, cancellationToken);
		TempData["success"] = "Item Has Deleted Successfuly";
		return RedirectToAction(nameof(List));
	}


}
