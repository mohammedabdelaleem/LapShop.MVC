using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LapShop.MVC.Controllers;
public class ReviewController(IReviewService reviewService) : Controller
{
	private readonly IReviewService _reviewService = reviewService;

	public async Task<IActionResult> Index()
	{
		return View(await _reviewService.GetAllAsync());
	}
}
