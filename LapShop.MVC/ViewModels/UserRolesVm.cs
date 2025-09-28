namespace LapShop.MVC.ViewModels;

	public class UserRolesVm
	{
		public ApplicationUser User { get; set; }
		public List<string> UserRoles { get; set; } = [];
	}
