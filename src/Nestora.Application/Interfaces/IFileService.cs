using Microsoft.AspNetCore.Http;

namespace Nestora.Application.Interfaces;

public interface IFileService
{
    Task<string> UploadFileAsync(IFormFile file, string folderName);
    void DeleteFile(string filePath);
}
