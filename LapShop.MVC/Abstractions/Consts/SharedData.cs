namespace LapShop.MVC.Abstractions.Consts;

public static class SharedData
{
	//public const string AdminArea = "admin";
	public enum SettingsPhotoes
	{
		Logo = 1 , 
		MiddleBanner = 2,
		LastBanner = 3
	}

	public const string StateManagementKey = "Cart";

   public class Status
	{
		public const string Pending = "Pending";
		public const string Approve = "Approved";
		public const string Proccessing = "Proccessing";
		public const string Cancelled = "Cancelled";
		public const string Shipped = "Shipped";
		public const string Refund = "Refund";
		public const string Rejected = "Rejected";
	}

}
