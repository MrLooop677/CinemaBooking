using CinemaBooking.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace CinemaBooking.Services
{
    public class FileService : IFileService
    {
        public async Task<string> SaveFileAsync(IFormFile file, string folderName)
        {
            if (file == null) throw new ArgumentNullException(nameof(file));

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", folderName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName;
        }

        public void DeleteFile(string? fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName)) return;

            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", folderName, fileName);
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
