using UploadFileAPI.Models;

namespace UploadFileAPI.Repo
{
    public interface IFileRepository
    {
            
        Task<int> InsertAsync(FileUplods record);
        Task<IEnumerable<FileUplods>> GetFilesByStudentIdAsync(string studentId);
    }

}

