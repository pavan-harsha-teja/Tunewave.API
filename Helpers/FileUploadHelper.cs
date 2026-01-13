using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Tunewave.API.Helpers
{
    public class FileUploadHelper : IFileUploadHelper
    {
        private readonly string _basePath;

        public FileUploadHelper(IWebHostEnvironment env)
        {
            // ✅ SAFE IIS PATH
            _basePath = Path.Combine(env.ContentRootPath, "UploadedFiles");

            if (!Directory.Exists(_basePath))
                Directory.CreateDirectory(_basePath);
        }

        public async Task<string> SavePanCardAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file provided");

            var panFolder = Path.Combine(_basePath, "PAN");
            if (!Directory.Exists(panFolder))
                Directory.CreateDirectory(panFolder);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(panFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return filePath;
        }

        public async Task<Guid> SaveFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file provided");

            var fileId = Guid.NewGuid();
            var filePath = Path.Combine(_basePath, $"{fileId}_{file.FileName}");

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return fileId;
        }

        public Task<Stream?> GetFileAsync(Guid fileId)
        {
            var files = Directory.GetFiles(_basePath, $"{fileId}_*");
            if (files.Length == 0)
                return Task.FromResult<Stream?>(null);

            return Task.FromResult<Stream?>(new FileStream(files[0], FileMode.Open, FileAccess.Read));
        }
        public static async Task<string> UploadAsync(
        IFormFile file,
        string folderPath)
        {
            if (file == null || file.Length == 0)
                return null;

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var fullPath = Path.Combine(folderPath, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return fullPath;
        }
    }
}
