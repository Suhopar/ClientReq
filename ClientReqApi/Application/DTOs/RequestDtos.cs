namespace ClientReqApi.Application.DTOs;

public record RequestDto(
    int Id,
    string Title,
    string? Description,
    string Priority,
    string? Category,
    DateTime CreatedAt,
    DateTime UpdatedAt
);  

public record CreateRequestDto(
    string Title,
    string? Description,
    string Priority,
    string? Category
);
public record UpdateRequestDto(
    string Title,
    string? Description,
    string Priority,
    string? Category
);  

