using Store001Api.Application.Mediator;
using Store001Api.Domain.Primitives;

namespace Store001Api.Application.Features.Categories.Commands.DeleteCategory;

public record DeleteCategoryCommand(Guid Id) : IRequest<Result<Unit>>;
