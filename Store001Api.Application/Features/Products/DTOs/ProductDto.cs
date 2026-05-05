using Store001Api.Domain.Enums;

namespace Store001Api.Application.Features.Products.DTOs;

public record ProductDto(
    Guid Id,
    string Name,
    decimal Price,
    Guid CategoryId,
    StatusDataPolicy Status
);
