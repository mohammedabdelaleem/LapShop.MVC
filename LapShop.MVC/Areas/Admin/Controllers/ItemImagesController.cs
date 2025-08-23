using LapShop.MVC.Models;
using LapShop.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace LapShop.MVC.Areas.Admin.Controllers;

[Area("Admin")]
public class ItemImagesController(IItemImagesService itemImagesService, IFileService fileService) : Controller
{
	private readonly IItemImagesService _itemImagesService = itemImagesService;
	private readonly IFileService _fileService = fileService;


	// Show all images for item
	public async Task<IActionResult> List(int itemId, CancellationToken cancellationToken = default)
	{
		ViewBag.ItemId = itemId;
		var images = await _itemImagesService.GetImagesAsync(itemId, cancellationToken);
		return View(images);
	}

	// Upload new images
	[HttpPost]
	public async Task<IActionResult> Upload(int itemId, List<IFormFile> files, CancellationToken cancellationToken = default)
	{
		if (files != null && files.Count > 0)
		{
			// 1. Upload to disk
			var uploadedNames = await _fileService.UploadImagesAsync(files, "Items", cancellationToken);

			// 2. Save in DB
			await _itemImagesService.SaveAsync(itemId, uploadedNames, cancellationToken);
		}

		return RedirectToAction(nameof(List), new { itemId });
	}

	// Set one image as default
	[HttpPost]
	public async Task<IActionResult> SetDefault(int imageId, int itemId, CancellationToken cancellationToken = default)
	{
		await _itemImagesService.SetDefaultAsync(imageId, itemId, cancellationToken);
		return RedirectToAction(nameof(List), new { itemId });
	}

	// Delete an image
	[HttpPost]
	public async Task<IActionResult> Delete(int imageId, int itemId, CancellationToken cancellationToken = default)
	{
		await _itemImagesService.DeleteAsync(imageId, cancellationToken);
		return RedirectToAction(nameof(List), new { itemId });
	}
}
