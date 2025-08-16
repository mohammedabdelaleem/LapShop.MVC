using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LapShop.MVC.Models;

public class TbPage
{
	[ValidateNever]
	public int Id { get; set; }


	[Required]
	public string Title { get; set; }
	[Required]
	public string Description { get; set; } // text editor <html>
	public string MetaKeyword { get; set; } // meta for seo
	public string MetaDescription { get; set; }
	public string ImageName { get; set; }
	public int CurrentState { get; set; } = 1;
	public DateTime CreatedDate { get; set; }
	public string CreatedBy { get; set; } = null!;
	public DateTime? UpdatedDate { get; set; }
	public string? UpdatedBy { get; set; }
}
