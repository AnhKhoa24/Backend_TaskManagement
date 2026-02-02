using Common;
using Contracts;

namespace Services.Interfaces;

public interface ITask
{
    Task<List<TodoTaskResponse>> GetAsync();
    Task<Result<TodoTaskResponse>> AddAsync(TodoTaskInsertRequest request);
    Task<Result<TodoTaskResponse>> UpdateAsync(TodoTaskPutRequest request);
    Task<Result<TodoTaskResponse>> RemoveAsync(Guid Id);
}
