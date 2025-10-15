using UploadFileAPI.Models;
using UploadFileAPI.Repo;
using UploadFileAPI.Repositories;

namespace UploadFileAPI.Services
{
    public class FileService : IFileService
    {
        private readonly IFileRepository _repo;
        private readonly IWebHostEnvironment _env;

        public FileService(IFileRepository repo, IWebHostEnvironment env)
        {
            _repo = repo;
            _env = env;
        }

        public async Task<FileUplods> SaveFileAsync(IFormFile file, FileUploadsDto meta, CancellationToken ct = default)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty.");

            var ext = Path.GetExtension(file.FileName);
            var uploadRoot = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads");
            Directory.CreateDirectory(uploadRoot);

            var storedFileName = $"{Guid.NewGuid()}{ext}";
            var subFolder = DateTime.UtcNow.ToString("yyyyMMdd");
            var targetFolder = Path.Combine(uploadRoot, subFolder);
            Directory.CreateDirectory(targetFolder);

            var storedPath = Path.Combine(targetFolder, storedFileName);
            await using (var stream = new FileStream(storedPath, FileMode.Create))
            {
                await file.CopyToAsync(stream, ct);
            }

            var record = new FileUplods
            {
                StudentId = meta.StudentId,
                OriginalFileName = file.FileName,
                StoredFileName = storedFileName,
                StoredPath = Path.Combine("uploads", subFolder, storedFileName).Replace("\\", "/"),
                ContentType = file.ContentType,
                Size = file.Length
            };

            record.Id = await _repo.InsertAsync(record);
            record.UploadedOn = DateTime.UtcNow;
            return record;
        }

        public async Task<IEnumerable<FileUplods>> GetFilesByStudentIdAsync(string studentId)
        {
            return await _repo.GetFilesByStudentIdAsync(studentId);
        }
    }
}
