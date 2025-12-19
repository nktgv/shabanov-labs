using System.Net.Http.Json;
using RESTFul.Domain.Entities;

namespace RESTFul.Client.Services;

public class GroupService : IGroupService
{
    private readonly HttpClient _httpClient;

    public GroupService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Group>> GetAllAsync()
    {
        var result = await _httpClient.GetFromJsonAsync<List<Group>>("api/groups");
        return result ?? new List<Group>();
    }
}
