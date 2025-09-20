using System.Threading.Tasks;

namespace LapShop.MVC.Controllers;

public class AuthController
	(UserManager<ApplicationUser> userManager,
	SignInManager<ApplicationUser> signInManager, 
	RoleManager<ApplicationRole> roleManager,
	IEmailService emailService) : Controller
{
	private readonly UserManager<ApplicationUser> _userManager = userManager;
	private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
	private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
	private readonly IEmailService _emailService = emailService;

	public async Task<IActionResult> Register(string returnUrl=null)
	{
		ViewBag.ReturnUrl = returnUrl;

		var registerRequestVm = new RegisterVm
		{
			Roles = await _roleManager.Roles.Where(x => !x.IsDeleted).ToListAsync()
		};

		return View( registerRequestVm);
	}


	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Register(RegisterVm model, string returnUrl = null, CancellationToken cancellationToken = default)
	{
		if (!ModelState.IsValid)
		{
			model.Roles = await _roleManager.Roles.Where(x => !x.IsDeleted).ToListAsync(cancellationToken);
			return View(model);
		}

		if (await _userManager.Users.AnyAsync(x => x.Email == model.RegisterReq.Email, cancellationToken))
		{
			ModelState.AddModelError("Email.Duplicate", "This Email Is Found");
			model.Roles = await _roleManager.Roles.Where(x => !x.IsDeleted).ToListAsync(cancellationToken);
			return View(model);
		}

		// create new user
		var user = new ApplicationUser
		{
			FirstName = model.RegisterReq.FirstName,
			LastName = model.RegisterReq.LastName,
			Email = model.RegisterReq.Email,
			UserName = model.RegisterReq.Email,
			PhoneNumber = model.RegisterReq.Phone
		};

		var result = await _userManager.CreateAsync(user, model.RegisterReq.Password);

		if (result.Succeeded)
		{
			// auto login if not admin <...........super............>
			if (!User.IsInRole(DefaultRoles.Admin))
			{
				await _signInManager.SignInAsync(user, isPersistent: true);
			}

			// Assign role: if admin selected one → use it, otherwise fallback to DefaultRoles.Member
			var selectedRole = !string.IsNullOrWhiteSpace(model.RegisterReq.Role)
				? model.RegisterReq.Role
				: DefaultRoles.Member;

			// ensure role exists
			if (!await _roleManager.RoleExistsAsync(selectedRole))
			{
				await _roleManager.CreateAsync(new ApplicationRole { Name = selectedRole });
			}

			var roleResult = await _userManager.AddToRoleAsync(user, selectedRole);
			if (!roleResult.Succeeded)
			{
				foreach (var error in roleResult.Errors)
					ModelState.AddModelError("", error.Description);

				model.Roles = await _roleManager.Roles.Where(x => !x.IsDeleted).ToListAsync(cancellationToken);
				return View(model);
			}

			// redirect
			if (!string.IsNullOrEmpty(returnUrl))
				return Redirect(returnUrl);

			if (User.IsInRole(DefaultRoles.Admin))
			{
				return RedirectToAction("List", "User",new {area= DefaultRoles.Admin });
			}

			return RedirectToAction("Index", "Home");
		}

		foreach (var error in result.Errors)
		{
			ModelState.AddModelError("", error.Description);
		}

		model.Roles = await _roleManager.Roles.Where(x => !x.IsDeleted).ToListAsync(cancellationToken);
		return View(model);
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


	public  IActionResult VerifyEmail()
	{
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> VerifyEmail(VerifyEmailVm model)
	{
		if(!ModelState.IsValid) 
			return View(model);

		if(await _userManager.FindByEmailAsync(model.Email) is not { } user)
		{
			ModelState.AddModelError("", "User Not Found");
			return View(model);
		}

	var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
		var resetLink = Url.Action("ChangePassword", "Auth", new {email = user.Email , token = resetToken} , Request.Scheme);

		var subject = "Reset Password";
		var body = $"Please Reset Your Password By Clicking Here: <a href='{resetLink}'>Reset Password</a>";

		await _emailService.SendEmailAsync(user.Email, subject, body);

		return RedirectToAction("SentEmail");
	}


	public IActionResult SentEmail()
	{
		return View();
	}

	public IActionResult ChangePassword(string email, string token)
	{
		if(string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
			return RedirectToAction(nameof(VerifyEmail));

		
		return View(new ChangePasswordVm { Email = email , Token = token, NewPassword="xxx", ConfirmedPassword="xxx"}); 
	}


	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> ChangePassword(ChangePasswordVm model)
	{
		//if (!ModelState.IsValid)
		//	{
		//		ModelState.AddModelError("", "Something Went Wrong");
		//		return View(model); 
		//	}

		if (await _userManager.FindByEmailAsync(model.Email) is not { } user)
		{
			ModelState.AddModelError("", "User Not Found");
			return View(model);
		}

		
		var resetResult = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
		if (!resetResult.Succeeded)
		{
			foreach (var error in resetResult.Errors)
				ModelState.AddModelError("", error.Description);

			return View(model);
		}


		return RedirectToAction("Login");

	}

}
