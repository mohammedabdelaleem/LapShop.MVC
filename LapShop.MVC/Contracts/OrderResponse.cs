namespace LapShop.MVC.Contracts;

public record OrderResponse
(
	int OrderId,
	DateTime Date,
	decimal TotalAmount
	);