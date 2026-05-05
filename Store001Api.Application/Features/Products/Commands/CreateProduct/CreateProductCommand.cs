using Store001Api.Application.Mediator;
using Store001Api.Domain.Primitives;

namespace Store001Api.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(string Name, decimal Price, Guid CategoryId) : IRequest<Result<Guid>>;
