using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.Dtos;
using TaskTracker.Api.Entities;
using TaskTracker.Api.Services;

namespace TaskTracker.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _taskService.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskDto dto)
    {
        var result = await _taskService.CreateAsync(dto);
        return result.Success ? Ok(result.Message) : BadRequest(result.Message);
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateTaskDto dto)
    {
        var result = await _taskService.UpdateAsync(dto);
        return result.Success ? Ok(result.Message) : NotFound(result.Message);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _taskService.DeleteAsync(id);
        return result.Success ? Ok(result.Message) : NotFound(result.Message);
    }

    // YENİ: Tek Tıkla Durum Değiştirme (PATCH: api/tasks/1/toggle)
    [HttpPatch("{id}/toggle")]
    public async Task<IActionResult> ToggleComplete(int id)
    {
        var result = await _taskService.ToggleCompleteAsync(id);
        if (!result.Success) return NotFound(result.Message);
        return Ok(new { result.Message, result.IsCompleted });
    }

    [HttpGet("filter")]
    public async Task<IActionResult> Filter([FromQuery] int? categoryId, [FromQuery] bool? isCompleted, [FromQuery] TaskPriority? priority, [FromQuery] string? search)
        => Ok(await _taskService.FilterAsync(categoryId, isCompleted, priority, search));

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats() => Ok(await _taskService.GetStatsAsync());

    [HttpGet("paged")]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 5, [FromQuery] string sortBy = "id")
        => Ok(await _taskService.GetPagedAsync(page, pageSize, sortBy));

    [HttpGet("overdue")]
    public async Task<IActionResult> GetOverdueTasks() => Ok(await _taskService.GetOverdueTasksAsync());
}
