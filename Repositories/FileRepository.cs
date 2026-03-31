using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using AcademicEventAPI.Exceptions;

namespace AcademicEventAPI.Repositories;

public class FileRepository : IFileRepository
{
    private readonly string _basePath;

    public FileRepository(IWebHostEnvironment env)
    {
        _basePath = Path.Combine(env.ContentRootPath, "Data");
        if (!Directory.Exists(_basePath)) Directory.CreateDirectory(_basePath);
    }

    public bool Exists(string relativePath) => File.Exists(Path.Combine(_basePath, relativePath));

    public IEnumerable<T>? Load<T>(string relativePath)
    {
        var path = Path.Combine(_basePath, relativePath);
        if (!File.Exists(path)) return null;
        try
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<IEnumerable<T>>(json);
        }
        catch (IOException)
        {
            throw new BusinessException("Failed to read data file");
        }
    }

    public void Save<T>(string relativePath, IEnumerable<T> items)
    {
        var path = Path.Combine(_basePath, relativePath);
        try
        {
            var tmp = path + ".tmp";
            var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(tmp, json);
            File.Move(tmp, path, overwrite: true);
        }
        catch (IOException)
        {
            throw new BusinessException("Failed to write data file");
        }
    }
}