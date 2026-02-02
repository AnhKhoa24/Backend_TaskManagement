namespace Contracts;

public record TodoTaskResponse(Guid Id, string Title, string? Description, string Status, DateTime CreatedDate);
