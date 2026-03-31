namespace AcademicEventAPI.Repositories;

public interface IFileRepository
{
    bool Exists(string relativePath);
    IEnumerable<T>? Load<T>(string relativePath);
    void Save<T>(string relativePath, IEnumerable<T> items);
}