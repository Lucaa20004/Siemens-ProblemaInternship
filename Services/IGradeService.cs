using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

public interface IGradeService
{
    Task<IEnumerable<Item>> GetTopPassingGradesAsync(int n);
}