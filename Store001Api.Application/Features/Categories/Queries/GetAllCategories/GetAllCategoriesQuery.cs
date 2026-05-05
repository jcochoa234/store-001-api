using Store001Api.Application.Mediator;
using Store001Api.Application.Features.Categories.DTOs;
using Store001Api.Domain.Primitives;

namespace Store001Api.Application.Features.Categories.Queries.GetAllCategories;

public record GetAllCategoriesQuery(int Page = 1, int PageSize = 10, string? Search = null, string? SortField = null, string? SortOrder = null, string? Status = null) : IRequest<Result<PagedResponse<CategoryDto>>>;
