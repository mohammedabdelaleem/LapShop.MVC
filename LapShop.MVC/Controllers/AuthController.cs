namespace LapShop.MVC.Controllers;

public class AuthController
	(UserManager<ApplicationUser> userManager,
	SignInManager<ApplicationUser> signInManager, 
	RoleManager<ApplicationRole> roleManager): Controller
{
	private readonly UserManager<ApplicationUser> _userManager = userManager;
	private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
	private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

	public IActionResult Register(string returnUrl=null)
	{
		ViewBag.ReturnUrl = returnUrl;
		return View(new RegisterRequest("", "", "","",""));
	}


	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Register(RegisterRequest request, string returnUrl = null, CancellationToken cancellationToken = default)
	{
		if (!ModelState.IsValid)
			return View(nameof(Register), request);

		if (await _userManager.Users.AnyAsync(x => x.Email == request.Email, cancellationToken))
		{
			ModelState.AddModelError("Email.Duplicate", "This Email Is Found");
			return View(nameof(Register), request);
		}

		var user = new ApplicationUser()
		{
			FirstName = request.FirstName,
			LastName = request.LastName,
			Email = request.Email,
			UserName = request.Email,
			PhoneNumber = request.Phone
		};

		var result = await _userManager.CreateAsync(user, request.Password);

		if (result.Succeeded)
		{
			// auto login 
			await _signInManager.SignInAsync(user, isPersistent: true);

			// add to role 
			if (!await _roleManager.RoleExistsAsync(DefaultRoles.Member))
			{
				await _roleManager.CreateAsync(new ApplicationRole { Name = DefaultRoles.Member});
			}

			var roleResult = await _userManager.AddToRoleAsync(user, DefaultRoles.Member);
			if (!roleResult.Succeeded)
			{
				foreach (var error in roleResult.Errors)
					ModelState.AddModelError("", error.Description);
			}

			// redirect to the place where you came form
			if (!string.IsNullOrEmpty(returnUrl))
				return Redirect(returnUrl);

			return RedirectToAction("Index", "Home");
		}

		foreach (var error in result.Errors)
		{
			ModelState.AddModelError("", error.Description);
		}

		return View(request);
	}



	public IActionResult Login(string returnUrl=null)
	{
		ViewBag.ReturnUrl = returnUrl;
		return View(new LoginRequest("",""));
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Login(LoginRequest request, string returnUrl = null, CancellationToken cancellationToken = default)
	{
		if (!ModelState.IsValid)
			return View(request);

		var user = await _userManager.FindByEmailAsync(request.Email);
		if (user == null)
		{
			ModelState.AddModelError(string.Empty, "Invalid login attempt.");
			return View(request);
		}

		// Ensure lockout is enabled for this user
		if (!user.LockoutEnabled)
		{
			await _userManager.SetLockoutEnabledAsync(user, true);
		}

		var loginResult = await _signInManager.PasswordSignInAsync(
			user.UserName!,
			request.Password,
			isPersistent: true,   // Keep the user logged in
			lockoutOnFailure: true // Count failed attempts toward lockout
		);

		if (loginResult.Succeeded)
		{
			return string.IsNullOrEmpty(returnUrl) ? Redirect("~/") : Redirect(returnUrl);
		}

		if (loginResult.IsLockedOut)
		{
			ModelState.AddModelError(string.Empty, "Your account has been locked. Please try again later.");
			return View(request);
		}

		if (loginResult.IsNotAllowed)
		{
			ModelState.AddModelError(string.Empty, "You are not allowed to login. Please confirm your email or contact support.");
			return View(request);
		}

		if (loginResult.RequiresTwoFactor)
		{
			// redirect to 2FA page if you support 2FA
			return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = true });
		}

		// Default: invalid login
		ModelState.AddModelError(string.Empty, "Invalid login attempt.");
		return View(request);
	}


	public async Task<IActionResult> Logout()
	{
		await _signInManager.SignOutAsync();
		return Redirect("~/");
	}

	public IActionResult AccessDenied()
	{
			return View();
	}

	




}
