using UploadFileAPI.Models;

namespace UploadFileAPI.Repo
{
    public class FileRepository
    {
        using Dapper;
using System.Data;
using System.Data.SqlClient;
using UploadFileAPI.Models;

namespace UploadFileAPI.Repositories
    {
        public class FileRepository : IFileRepository
        {
            private readonly string _connectionString;

            public FileRepository(IConfiguration configuration)
            {
                _connectionString = configuration.GetConnectionString("DefaultConnection");
            }

            public async Task<int> InsertAsync(FileUplods record)
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@StudentId", record.StudentId);
                parameters.Add("@OriginalFileName", record.OriginalFileName);
                parameters.Add("@StoredFileName", record.StoredFileName);
                parameters.Add("@StoredPath", record.StoredPath);
                parameters.Add("@ContentType", record.ContentType);
                parameters.Add("@Size", record.Size);

                var newId = await conn.QuerySingleAsync<int>(
                    "sp_InsertFileUpload",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return newId;
            }

            public async Task<IEnumerable<FileUplods>> GetFilesByStudentIdAsync(string studentId)
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                return await conn.QueryAsync<FileUplods>(
                    "sp_GetFilesByStudentId",
                    new { StudentId = studentId },
                    commandType: CommandType.StoredProcedure
                );
            }
        }
    }

}

