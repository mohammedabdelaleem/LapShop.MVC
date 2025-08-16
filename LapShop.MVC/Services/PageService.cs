using LapShop.MVC.Contracts;
using LapShop.MVC.Persistance;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace LapShop.MVC.Services;

public class PageService(AppDBContext context) : IPageService
{
	private readonly AppDBContext _context = context;


	public async Task<List<TbPage>> GetAllAsync(CancellationToken cancellationToken = default)
			=> await _context.TbPages.Where(x => x.CurrentState != 0).ToListAsync(cancellationToken);

	public async Task<TbPage> GetAsync(int id, CancellationToken cancellationToken = default) 
			=> await _context.TbPages.SingleOrDefaultAsync(x => x.Id == id && x.CurrentState != 0, cancellationToken);


	public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var model = await GetAsync(id, cancellationToken);
		model.CurrentState = 0; 
		
		await _context.SaveChangesAsync(cancellationToken);
		return true;
	}

	public async Task<bool> SaveAsync(TbPage page, string userId, CancellationToken cancellationToken = default)
	{
		try
		{
			if (page.Id == 0)
			{
				page.CurrentState = 1;
				page.CreatedBy = userId;
				page.CreatedDate = DateTime.UtcNow;

				await _context.AddAsync(page, cancellationToken);
			}
			else
			{
				if (await GetAsync(page.Id) is not { } pageDB)
					return false;

				page.Adapt(pageDB); // Correct: copy page into pageDB

				pageDB.UpdatedBy = userId;
				pageDB.UpdatedDate = DateTime.UtcNow;
			}

			await _context.SaveChangesAsync(cancellationToken);
			return true;
		}
		catch (Exception ex)
		{
			// log ex
			return false;
		}
	}

	
	public async Task<string> GetImageFileAsync(int id, CancellationToken cancellationToken)
	{
		var item = await GetAsync(id, cancellationToken);

		return (item != null && !string.IsNullOrEmpty(item.ImageName)) ?
					 item.ImageName : "x.png";

	}



}
