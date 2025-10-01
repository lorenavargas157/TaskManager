using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Models;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers
{
    [ApiController]
    [Route("tasks")] 
    public class TasksController : ControllerBase
    {
        private readonly TaskService _service;

        public TasksController(TaskService service)
        {
            _service = service;
        }

        [HttpGet] // GET /tasks
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetAll()
        {
            var tasks = await _service.GetTasksAsync();
            return Ok(tasks);
        }

        [HttpPost] // POST /tasks
        public async Task<ActionResult<TaskItem>> Create([FromBody] TaskItem input)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var newTask = new TaskItem
            {
                Title = (input.Title ?? string.Empty).Trim(),
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _service.CreateTaskAsync(newTask);
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}/complete")]   // PUT /tasks/{id}/complete
        [HttpPatch("{id:int}/complete")] // PATCH /tasks/{id}/complete
        public async Task<ActionResult<TaskItem>> Complete(int id)
        {
            var updated = await _service.CompleteTaskAsync(id);
            if (updated is null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id:int}")] // DELETE /tasks/{id}
        public async Task<ActionResult> Delete(int id)
        {
            var ok = await _service.DeleteTaskAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
