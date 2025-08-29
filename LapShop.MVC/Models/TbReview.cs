namespace LapShop.MVC.Models;


//todo: add review Design
public class TbReview
{
	public int Id { get; set; }

	[MaxLength(200)]
	public string Name { get; set; }

	[DataType(DataType.EmailAddress)]
	[MaxLength(100)]
	public string Email { get; set; }

	[MaxLength(300)]
	public string Subject { get; set; }

	[MaxLength(1000)]
	public string Message { get; set; }
}
