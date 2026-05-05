using Store001Api.Application.Mediator;
using Store001Api.Domain.Primitives;

namespace Store001Api.Application.Features.Products.Commands.UpdateProduct;

public record UpdateProductCommand(Guid Id, string Name, decimal Price, Guid CategoryId) : IRequest<Result<Unit>>;
