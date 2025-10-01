using System.Net.Http.Json;
using TaskManager.Web.Models;

public class TasksApiClient : ITasksApiClient
{
    private readonly IHttpClientFactory _factory;

    public TasksApiClient(IHttpClientFactory factory)
    {
        _factory = factory;
    }

    public async Task<List<TaskItemDto>> GetAllAsync()
    {
        var client = _factory.CreateClient("TasksApi");
        var data = await client.GetFromJsonAsync<List<TaskItemDto>>("tasks");
        return data ?? new List<TaskItemDto>();
    }

    public async Task<TaskItemDto> CreateAsync(string title)
    {
        var client = _factory.CreateClient("TasksApi");
        var resp = await client.PostAsJsonAsync("tasks", new { title });
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<TaskItemDto>())!;
    }

    public async Task<TaskItemDto> CompleteAsync(int id)
    {
        var client = _factory.CreateClient("TasksApi");
        var resp = await client.PutAsync($"tasks/{id}/complete", null);
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<TaskItemDto>())!;
    }

    public async Task DeleteAsync(int id)
    {
        var client = _factory.CreateClient("TasksApi");
        var resp = await client.DeleteAsync($"tasks/{id}");
        resp.EnsureSuccessStatusCode();
    }
}
