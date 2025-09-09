namespace LapShop.MVC.Models;

public class RegisterVm
{
	public RegisterRequest RegisterReq { get; set; } = new RegisterRequest();
	public List<ApplicationRole> Roles { get; set; } = [];
}
