namespace LapShop.MVC.Services;

public interface IFileService
{
	Task<string> UploadImageAsync(IFormFile image, string savedFolderName, string? oldFileName = null, CancellationToken cancellationToken = default);
}
