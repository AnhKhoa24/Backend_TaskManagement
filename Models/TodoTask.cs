namespace Models;

public class TodoTask
{
    public Guid Id { get; private set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public TodoTaskStatus Status { get; set; } = TodoTaskStatus.Todo;

    public DateTime CreatedDate { get; private set; }
}

public enum TodoTaskStatus
{
    Todo = 0,
    Doing = 1,
    Done = 2
}
