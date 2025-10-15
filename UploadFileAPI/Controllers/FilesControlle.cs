using Microsoft.AspNetCore.Mvc;
using UploadFileAPI.Models;
using UploadFileAPI.Services;

namespace UploadFileAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesControlle : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly ILogger<FilesControlle> _logger;

        public FilesControlle(IFileService fileService, ILogger<FilesControlle> logger)
        {
            _fileService = fileService;
            _logger = logger;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] FileUploadsDto meta, [FromForm] IFormFile file)
        {
            try
            {
                var result = await _fileService.SaveFileAsync(file, meta);
                return Ok(new
                {
                    message = "File uploaded successfully",
                    fileId = result.Id,
                    studentId = result.StudentId,
                    fileName = result.OriginalFileName,
                    path = result.StoredPath
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Upload failed");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("getbystudent")]
        public async Task<IActionResult> GetByStudent([FromForm] string studentId)
        {
            var files = await _fileService.GetFilesByStudentIdAsync(studentId);
            return Ok(files);
        }
    }
}
