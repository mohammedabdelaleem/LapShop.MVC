namespace LapShop.MVC.ViewModels;

public class RegisterVm
{
	public RegisterRequest RegisterReq { get; set; } = new RegisterRequest();
	public List<ApplicationRole> Roles { get; set; } = [];
}
