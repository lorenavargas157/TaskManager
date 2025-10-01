using TaskManager.Web.Models;

public interface ITasksApiClient
{
    Task<List<TaskItemDto>> GetAllAsync();
    Task<TaskItemDto> CreateAsync(string title);
    Task<TaskItemDto> CompleteAsync(int id);
    Task DeleteAsync(int id);
}
