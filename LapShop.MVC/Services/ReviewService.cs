namespace LapShop.MVC.Services;

public class ReviewService(AppDBContext context) : IReviewService
{
	private readonly AppDBContext _context = context;



	public async Task<List<TbReview>> GetAllAsync(CancellationToken cancellationToken = default)
		=>	await _context.TbReviews.ToListAsync(cancellationToken) ;

	public async Task<TbReview> GetAsync(int id, CancellationToken cancellationToken = default)
	  => await _context.TbReviews.SingleOrDefaultAsync(r => r.Id == id, cancellationToken);

	public async Task<bool> SaveAsync (TbReview review, CancellationToken cancellationToken=default)
	{
		if(review.Id == 0)
		{
			await _context.AddAsync(review, cancellationToken);
		}else
		{
			var item = await GetAsync(review.Id, cancellationToken);
			review.Adapt(item);
			item.Id = review.Id;////
		}

		await _context.SaveChangesAsync(cancellationToken);
		return true;
	}
}
