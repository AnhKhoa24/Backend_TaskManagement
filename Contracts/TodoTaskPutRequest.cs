namespace Contracts;

public record TodoTaskPutRequest(Guid Id, string Title, string? Description, string Status);
