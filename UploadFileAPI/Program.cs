using Microsoft.Extensions.FileProviders;
using UploadFileAPI.Repo;
using UploadFileAPI.Repositories;
using UploadFileAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IFileRepository, FileRepository>();
builder.Services.AddScoped<IFileService, FileService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        b => b.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
Directory.CreateDirectory(uploadPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadPath),
    RequestPath = "/uploads"
});

app.MapControllers();
app.Run();
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


//CREATE DATABASE StudentFileDB;
//GO
//USE StudentFileDB;
//GO

//CREATE TABLE FileUploads (
//    Id INT IDENTITY(1,1) PRIMARY KEY,
//    StudentId NVARCHAR(50),
//    OriginalFileName NVARCHAR(255),
//    StoredFileName NVARCHAR(255),
//    StoredPath NVARCHAR(500),
//    ContentType NVARCHAR(100),
//    Size BIGINT,
//    UploadedOn DATETIME DEFAULT GETDATE()
//);
//GO

//CREATE PROCEDURE sp_InsertFileUpload
//    @StudentId NVARCHAR(50),
//    @OriginalFileName NVARCHAR(255),
//    @StoredFileName NVARCHAR(255),
//    @StoredPath NVARCHAR(500),
//    @ContentType NVARCHAR(100),
//    @Size BIGINT
//AS
//BEGIN
//    INSERT INTO FileUploads (StudentId, OriginalFileName, StoredFileName, StoredPath, ContentType, Size)
//    VALUES (@StudentId, @OriginalFileName, @StoredFileName, @StoredPath, @ContentType, @Size);

//SELECT SCOPE_IDENTITY();
//END;
//GO

//CREATE PROCEDURE sp_GetFilesByStudentId
//    @StudentId NVARCHAR(50)
//AS
//BEGIN
//    SELECT * FROM FileUploads WHERE StudentId = @StudentId ORDER BY UploadedOn DESC;
//END;
