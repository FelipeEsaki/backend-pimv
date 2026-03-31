using System.Linq.Expressions;

namespace AcademicEventAPI.Helpers;

internal static class LinqExtensions
{
    // Conditional Where
    public static IQueryable<T> WhereIf<T>(this IQueryable<T> source, bool condition, Expression<Func<T, bool>> predicate)
    {
        return condition ? source.Where(predicate) : source;
    }

    // Simple sort helper: accepts "name" or "institution" or null
    public static IQueryable<AcademicEventAPI.Models.Participant> ApplySort(this IQueryable<AcademicEventAPI.Models.Participant> source, string? sort)
    {
        if (string.IsNullOrWhiteSpace(sort)) return source.OrderBy(p => p.Name);
        return sort!.ToLower() switch
        {
            "name" => source.OrderBy(p => p.Name),
            "institution" => source.OrderBy(p => p.Institution),
            _ => source
        };
    }
}
