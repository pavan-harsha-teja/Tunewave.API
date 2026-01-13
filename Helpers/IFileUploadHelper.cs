namespace Tunewave.API.Helpers
{
    public interface IFileUploadHelper
    {
        Task<string> SavePanCardAsync(IFormFile file);

        Task<Guid> SaveFileAsync(IFormFile file);

        Task<Stream?> GetFileAsync(Guid fileId);
    }
}
