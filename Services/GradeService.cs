using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

public class GradeService : IGradeService
{
    private readonly IItemReader _reader;

    public GradeService(IItemReader reader)
    {
        _reader = reader;
    }

    public async Task<IEnumerable<Item>> GetTopPassingGradesAsync(int n)
    {
        var allItems = await _reader.GetAllAsync();

        var filteredItems = allItems
            .Where(item => item.IsActive && item.Value >= 5)
            .Take(n);

        return filteredItems;
    }
}