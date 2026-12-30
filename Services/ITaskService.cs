using TaskTracker.Api.Dtos;
using TaskTracker.Api.Entities;

namespace TaskTracker.Api.Services;

public interface ITaskService
{
    Task<object> GetAllAsync(int userId);
    Task<(bool Success, string Message)> CreateAsync(CreateTaskDto dto, int userId);
    Task<(bool Success, string Message)> UpdateAsync(UpdateTaskDto dto, int userId);
    Task<(bool Success, string Message)> DeleteAsync(int id, int userId);
    Task<(bool Success, string Message, bool? IsCompleted)> ToggleCompleteAsync(int id, int userId);
    Task<object> FilterAsync(int userId, int? categoryId, bool? isCompleted, TaskPriority? priority, string? search);
    Task<object> GetStatsAsync(int userId);
    Task<object> GetPagedAsync(int userId, int page, int pageSize, string sortBy);
    Task<object> GetOverdueTasksAsync(int userId);
}