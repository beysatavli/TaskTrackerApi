using TaskTracker.Api.Dtos;
using TaskTracker.Api.Entities;

namespace TaskTracker.Api.Services;

public interface ITaskService
{
    Task<object> GetAllAsync();
    Task<(bool Success, string Message)> CreateAsync(CreateTaskDto dto);
    Task<(bool Success, string Message)> UpdateAsync(UpdateTaskDto dto);
    Task<(bool Success, string Message)> DeleteAsync(int id);
    Task<(bool Success, string Message, bool? IsCompleted)> ToggleCompleteAsync(int id);
    Task<object> FilterAsync(int? categoryId, bool? isCompleted, TaskPriority? priority, string? search);
    Task<object> GetStatsAsync();
    Task<object> GetPagedAsync(int page, int pageSize, string sortBy);
    Task<object> GetOverdueTasksAsync();
}