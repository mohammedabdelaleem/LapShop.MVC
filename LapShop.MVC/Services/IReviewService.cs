namespace LapShop.MVC.Services;

public interface IReviewService
{
	Task<bool> SaveAsync(TbReview review, CancellationToken cancellationToken = default);
}
