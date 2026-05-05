using Store001Api.Application.Mediator;
using Store001Api.Domain.Primitives;

namespace Store001Api.Application.Features.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(string Name, string Description) : IRequest<Result<Guid>>;
