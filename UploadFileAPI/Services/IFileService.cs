using Microsoft.AspNetCore.Http;
using UploadFileAPI.Models;

namespace UploadFileAPI.Services
{
    public interface IFileService
    {
        Task<FileUplods> SaveFileAsync(IFormFile file, FileUploadsDto meta, CancellationToken ct = default);
        Task<IEnumerable<FileUplods>> GetFilesByStudentIdAsync(string studentId);
    }
}
