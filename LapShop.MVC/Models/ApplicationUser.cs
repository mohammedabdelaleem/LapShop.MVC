using System.ComponentModel.DataAnnotations.Schema;

namespace LapShop.MVC.Models;

public sealed class ApplicationUser : IdentityUser
{
	public ApplicationUser()
	{
		Id = Guid.CreateVersion7().ToString();
		ConcurrencyStamp = Guid.CreateVersion7().ToString();
	}
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;

	[StringLength(30)]
	public string City { get; set; }

	[StringLength(100)]
	public string Address { get; set; }

	public bool IsDisabled { get; set; }

	[NotMapped]
	public string FullName => FirstName + ' ' + LastName;


}
