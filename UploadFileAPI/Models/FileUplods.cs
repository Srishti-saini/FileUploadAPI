namespace UploadFileAPI.Models
{
    public class FileUplods
    {
      
   
            public int Id { get; set; }
            public string StudentId { get; set; } = string.Empty;
            public string OriginalFileName { get; set; } = string.Empty;
            public string StoredFileName { get; set; } = string.Empty;
            public string StoredPath { get; set; } = string.Empty;
            public string? ContentType { get; set; }
            public long Size { get; set; }
            public DateTime UploadedOn { get; set; }
        }
    }


    public class FileUploadsDto
    {
        public string StudentId { get; set; } = string.Empty;
    }


