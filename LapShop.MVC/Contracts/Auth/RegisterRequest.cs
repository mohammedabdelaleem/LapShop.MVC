using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LapShop.MVC.Contracts.Auth;

public class RegisterRequest
{
	[Required,Length(2,225)]
	public string FirstName { get; set; }

	[Required, Length(2, 225)]
	public string LastName { get; set; }

	[Required, Length(2, 225),EmailAddress]
	public string Email { get; set; }    // email is the username in my app , if not append the username


	[Required, Length(2, 225)]
	public string Password { get; set; } // we can recive the confirmed email also , but we will let this to the frontend 
	

	[Required, Length(2, 225)]
	public string Phone { get; set; }


	[ValidateNever]
	public  string Role { get; set; }

}
	