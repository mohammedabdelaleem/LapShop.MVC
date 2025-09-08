
namespace LapShop.MVC.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]

public class UserController(
	UserManager<ApplicationUser >userManager,
	RoleManager<ApplicationRole> roleManager) : Controller
{
	private readonly UserManager<ApplicationUser> _userManager = userManager;
	private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

	public async Task<IActionResult> List(CancellationToken cancellationToken=default)
	{

		var model = new List< UserRolesVm>();
		

		// all users without { me [login user] }
	var users =	await _userManager.Users.Where(x=>x.Id != User.GetUserId()).ToListAsync(cancellationToken);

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
		
		return RedirectToAction(nameof(List));

	}


		public async Task<IActionResult> LockUnlock(string id)
		{
			if (string.IsNullOrEmpty(id))
				return NotFound();

			var user = await _userManager.FindByIdAsync(id);
			if (user == null)
				return NotFound();

			if (user.LockoutEnd != null && user.LockoutEnd > DateTime.UtcNow)
			{
				//  Unlock
				user.LockoutEnd = DateTime.UtcNow;
				TempData["success"] = "User unlocked successfully";
			}
			else
			{
				//  Lock for 100 years 
				user.LockoutEnd = DateTime.UtcNow.AddYears(100);
				TempData["success"] = "User locked successfully";
			}

			await _userManager.UpdateAsync(user);
			return RedirectToAction(nameof(List));
	}
	}



