using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LapShop.MVC.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]

public class UserController(
	UserManager<ApplicationUser >userManager,
	RoleManager<ApplicationRole> roleManager) : Controller
{
	private readonly UserManager<ApplicationUser> _userManager = userManager;
	private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

	public async Task<IActionResult> Index(CancellationToken cancellationToken=default)
	{

		var model = new List< UserRolesVm>();
		

		// all users 
	var users =	await _userManager.Users.ToListAsync(cancellationToken);

		foreach (var user in users)
		{
			var userRoles = await _userManager.GetRolesAsync(user);

			model.Add(new UserRolesVm { User = user , UserRoles = (List<string>)userRoles });
		}

		// all roles
		ViewBag.AllRoles= await _roleManager.Roles.ToListAsync(cancellationToken);


		return View(model);
	}


	//[HttpPost]
	public async Task<IActionResult> UpdateUserRole(UserRoleRequest request , CancellationToken cancellationToken = default)
	{
		var user = await _userManager.FindByIdAsync(request.UserId);

		var result = await _userManager.AddToRoleAsync(user, request.RoleName);


		// success : adding new role 
		// else : removing the existing role

		if (!result.Succeeded)
		{ 
			await _userManager.RemoveFromRoleAsync(user, request.RoleName);	
		}
		
		return RedirectToAction(nameof(Index));

	}
}
