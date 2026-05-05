using Store001Api.Application.Mediator;
using Store001Api.Application.Features.Products.DTOs;

using Store001Api.Domain.Primitives;

namespace Store001Api.Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<Result<ProductDto>>;
