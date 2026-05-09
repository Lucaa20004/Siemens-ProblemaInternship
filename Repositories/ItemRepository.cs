using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;
using System.Text.Json;

namespace Siemens.Internship2026.GradeBook.Repositories;

public class ItemRepository : IItemReader
{
    private readonly HttpClient _httpClient;

    private const string DataSourceUrl =
        "https://gist.githubusercontent.com/ArdeleanTudor/8ea407832cd9794960e0e6bbd1319f6e/raw";
    public ItemRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    protected readonly List<Item> _items = new();
    protected int _nextId = 1;
    
    public async Task<IEnumerable<Item>> GetAllAsync()
    {
        var response = await _httpClient.GetStringAsync(DataSourceUrl);
        
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var wrapper = JsonSerializer.Deserialize<ItemResponse>(response, options);
        return wrapper?.Items ?? new List<Item>();
    }
    
    public async Task<Item?> GetByIdAsync(int id)
    {
        var item = await GetAllAsync();
        return item.FirstOrDefault(i => i.Id == id && i.IsActive);
    }

    
}
