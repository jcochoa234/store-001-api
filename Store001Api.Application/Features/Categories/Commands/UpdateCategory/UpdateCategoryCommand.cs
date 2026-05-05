using Store001Api.Application.Mediator;
using Store001Api.Domain.Primitives;

namespace Store001Api.Application.Features.Categories.Commands.UpdateCategory;

public record UpdateCategoryCommand(Guid Id, string Name, string Description) : IRequest<Result<Unit>>;
