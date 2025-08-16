using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LapShop.MVC.Controllers;
public class PageController(IPageService pageService) : Controller
{
	private readonly IPageService _pageService = pageService;

	public async Task<IActionResult> Index(int id, CancellationToken cancellationToken=default)
	{
		var page = await _pageService.GetAsync(id, cancellationToken );
		return View(page);
	}
}
