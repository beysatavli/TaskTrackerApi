using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Context;
using TaskTracker.Api.Dtos;
using TaskTracker.Api.Entities;

namespace TaskTracker.Api.Services;

public class TaskManager : ITaskService
{
    private readonly AppDbContext _context;

    public TaskManager(AppDbContext context)
    {
        _context = context;
    }

    public async Task<object> GetAllAsync()
    {
        return await _context.AppTasks
            .Include(x => x.Category)
            .Select(x => new
            {
                x.Id,
                x.Title,
                x.Description,
                x.IsCompleted,
                Priority = x.Priority.ToString(),
                x.DueDate,
                x.CreatedDate,
                CategoryName = x.Category.Name
            })
            .ToListAsync();
    }

    public async Task<(bool Success, string Message)> CreateAsync(CreateTaskDto dto)
    {
        var categoryExists = await _context.Categories.AnyAsync(x => x.Id == dto.CategoryId);
        if (!categoryExists) return (false, "Belirtilen CategoryId bulunamadı.");

        var task = new AppTask
        {
            Title = dto.Title,
            Description = dto.Description,
            IsCompleted = false,
            CategoryId = dto.CategoryId,
            Priority = dto.Priority,
            DueDate = dto.DueDate?.ToUniversalTime()
        };

        await _context.AppTasks.AddAsync(task);
        await _context.SaveChangesAsync();
        return (true, "Görev başarıyla eklendi!");
    }

    public async Task<(bool Success, string Message)> UpdateAsync(UpdateTaskDto dto)
    {
        var task = await _context.AppTasks.FindAsync(dto.Id);
        if (task == null) return (false, "Görev bulunamadı.");

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.IsCompleted = dto.IsCompleted;
        task.CategoryId = dto.CategoryId;
        task.Priority = dto.Priority;
        task.DueDate = dto.DueDate?.ToUniversalTime();

        await _context.SaveChangesAsync();
        return (true, "Görev başarıyla güncellendi!");
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int id)
    {
        var task = await _context.AppTasks.FindAsync(id);
        if (task == null) return (false, "Görev bulunamadı.");

        _context.AppTasks.Remove(task);
        await _context.SaveChangesAsync();
        return (true, "Görev başarıyla silindi!");
    }

    // YENİ: Tek Tıkla Tamamlandı / Tamamlanmadı Geçişi
    public async Task<(bool Success, string Message, bool? IsCompleted)> ToggleCompleteAsync(int id)
    {
        var task = await _context.AppTasks.FindAsync(id);
        if (task == null) return (false, "Görev bulunamadı.", null);

        task.IsCompleted = !task.IsCompleted;
        await _context.SaveChangesAsync();

        string statusText = task.IsCompleted ? "tamamlandı" : "tamamlanmadı olarak güncellendi";
        return (true, $"Görev {statusText}.", task.IsCompleted);
    }

    public async Task<object> FilterAsync(int? categoryId, bool? isCompleted, TaskPriority? priority, string? search)
    {
        var query = _context.AppTasks.Include(x => x.Category).AsQueryable();

        if (categoryId.HasValue) query = query.Where(x => x.CategoryId == categoryId.Value);
        if (isCompleted.HasValue) query = query.Where(x => x.IsCompleted == isCompleted.Value);
        if (priority.HasValue) query = query.Where(x => x.Priority == priority.Value);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Title.ToLower().Contains(search.ToLower()) ||
                                     (x.Description != null && x.Description.ToLower().Contains(search.ToLower())));

        return await query.Select(x => new
        {
            x.Id,
            x.Title,
            x.Description,
            x.IsCompleted,
            Priority = x.Priority.ToString(),
            x.DueDate,
            CategoryName = x.Category.Name
        }).ToListAsync();
    }

    public async Task<object> GetStatsAsync()
    {
        var totalTasks = await _context.AppTasks.CountAsync();
        var completedTasks = await _context.AppTasks.CountAsync(x => x.IsCompleted);
        var highPriorityCount = await _context.AppTasks.CountAsync(x => x.Priority == TaskPriority.High && !x.IsCompleted);

        return new
        {
            TotalTasks = totalTasks,
            CompletedTasks = completedTasks,
            PendingTasks = totalTasks - completedTasks,
            HighPriorityPending = highPriorityCount,
            CompletionRate = totalTasks == 0 ? 0 : Math.Round((double)completedTasks / totalTasks * 100, 1)
        };
    }

    public async Task<object> GetPagedAsync(int page, int pageSize, string sortBy)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 50) pageSize = 5;

        var query = _context.AppTasks.Include(x => x.Category).AsQueryable();

        query = sortBy.ToLower() switch
        {
            "priority" => query.OrderByDescending(x => x.Priority),
            "duedate" => query.OrderBy(x => x.DueDate),
            "title" => query.OrderBy(x => x.Title),
            _ => query.OrderBy(x => x.Id)
        };

        var totalRecords = await query.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new
            {
                x.Id,
                x.Title,
                x.IsCompleted,
                Priority = x.Priority.ToString(),
                x.DueDate,
                CategoryName = x.Category.Name
            })
            .ToListAsync();

        return new
        {
            CurrentPage = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages,
            Data = items
        };
    }

    public async Task<object> GetOverdueTasksAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.AppTasks
            .Include(x => x.Category)
            .Where(x => !x.IsCompleted && x.DueDate.HasValue && x.DueDate < now)
            .OrderBy(x => x.DueDate)
            .Select(x => new
            {
                x.Id,
                x.Title,
                Priority = x.Priority.ToString(),
                x.DueDate,
                DaysOverdue = Math.Round((now - x.DueDate.Value).TotalDays, 1),
                CategoryName = x.Category.Name
            })
            .ToListAsync();
    }
}
