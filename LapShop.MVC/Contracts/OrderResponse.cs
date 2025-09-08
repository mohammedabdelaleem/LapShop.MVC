namespace LapShop.MVC.Contracts;

public record OrderResponse
(
	int Id,
	DateTime Date,
	decimal TotalAmount
	);