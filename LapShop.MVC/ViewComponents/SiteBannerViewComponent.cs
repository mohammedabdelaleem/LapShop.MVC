using Microsoft.AspNetCore.Mvc;

namespace LapShop.MVC.ViewComponents;

public class SiteBannerViewComponent(ISettingsService settingsService) : ViewComponent
{
	private readonly ISettingsService _settingsService = settingsService;

	public async Task<IViewComponentResult> InvokeAsync()
		=> View(await _settingsService.GetAsync() ?? new TbSettings());
}
