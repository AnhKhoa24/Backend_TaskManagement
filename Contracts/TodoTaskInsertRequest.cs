namespace Contracts;

public record TodoTaskInsertRequest(string Title, string? Description, string Status);