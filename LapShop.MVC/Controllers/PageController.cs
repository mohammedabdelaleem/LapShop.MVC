using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LapShop.MVC.Controllers;
public class PageController(
	IPageService pageService,
	IReviewService reviewService) : Controller
{
	private readonly IPageService _pageService = pageService;
	private readonly IReviewService _reviewService = reviewService;

	public async Task<IActionResult> Index(int id, CancellationToken cancellationToken=default)
	{
		var page = await _pageService.GetAsync(id, cancellationToken );
		return View(page);
	}

	public IActionResult ContactUs(TbReview review)
	{
		return View(review);
	}


	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> SendReview(TbReview review, CancellationToken cancellationToken=default)
	{
		if (!ModelState.IsValid)
		{
			return RedirectToAction(nameof(ContactUs));
		}

		await _reviewService.SaveAsync(review, cancellationToken);
		return RedirectToAction(actionName: "Index", controllerName: "Home");
	}
}
