using Common;
using Contracts;
using Database;
using Microsoft.EntityFrameworkCore;
using Models;
using Services.Interfaces;

namespace Services.Behaviors;

internal sealed class TaskBehaviors : ITask
{
   private readonly ApplicationDbContext _context;

   public TaskBehaviors(ApplicationDbContext context)
   {
      _context = context;
   }

   public async Task<Result<TodoTaskResponse>> AddAsync(TodoTaskInsertRequest request)
   {
      if (request is not { Title: { Length: > 0 }, Status: { Length: > 0 } })
      {
         return Result<TodoTaskResponse>
            .Failure("Title and Status are required");
      }

      if (!Enum.TryParse<TodoTaskStatus>(request.Status, true, out var status))
      {
         return Result<TodoTaskResponse>
            .Failure("Invalid status");
      }

      var task = new TodoTask
      {
         Title = request.Title,
         Description = request.Description,
         Status = status
      };

      _context.TodoTasks.Add(task);
      await _context.SaveChangesAsync();

      var response = new TodoTaskResponse(
         task.Id,
         task.Title,
         task.Description,
         task.Status.ToString(),
         task.CreatedDate);

      return Result<TodoTaskResponse>.Success(response);
   }

   public async Task<List<TodoTaskResponse>> GetAsync()
   {
      var taskList = await _context.TodoTasks
                        .Select(o => new TodoTaskResponse(o.Id, o.Title, o.Description, o.Status.ToString(), o.CreatedDate))
                        .ToListAsync();
      return taskList;
   }

   public async Task<Result<TodoTaskResponse>> RemoveAsync(Guid id)
   {
      if (id == Guid.Empty)
         return Result<TodoTaskResponse>.Failure("Invalid id");

      var task = await _context.TodoTasks.FindAsync(id);

      if (task is null)
         return Result<TodoTaskResponse>.Failure("Task not found");

      _context.TodoTasks.Remove(task);
      await _context.SaveChangesAsync();

      var response = new TodoTaskResponse(
         task.Id,
         task.Title,
         task.Description,
         task.Status.ToString(),
         task.CreatedDate);

      return Result<TodoTaskResponse>.Success(response);
   }

   public async Task<Result<TodoTaskResponse>> UpdateAsync(TodoTaskPutRequest request)
   {
      if (request is not
         {
            Id: var id,
            Title: { Length: > 0 },
            Status: { Length: > 0 }
         } || id == Guid.Empty)
      {
         return Result<TodoTaskResponse>
            .Failure("Id, Title and Status are required");
      }

      if (!Enum.TryParse<TodoTaskStatus>(request.Status, true, out var status))
      {
         return Result<TodoTaskResponse>
            .Failure("Invalid status");
      }

      var task = await _context.TodoTasks.FindAsync(request.Id);

      if (task is null)
         return Result<TodoTaskResponse>.Failure("Task not found");

      task.Title = request.Title;
      task.Description = request.Description;
      task.Status = status;

      await _context.SaveChangesAsync();

      var response = new TodoTaskResponse(
         task.Id,
         task.Title,
         task.Description,
         task.Status.ToString(),
         task.CreatedDate);

      return Result<TodoTaskResponse>.Success(response);
   }
}