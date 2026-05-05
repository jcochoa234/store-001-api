using Store001Api.Application.Mediator;
using Store001Api.Application.Features.Products.DTOs;
using Store001Api.Domain.Primitives;

namespace Store001Api.Application.Features.Products.Queries.GetProducts;

public record GetProductsQuery(int Page = 1, int PageSize = 10, string? Search = null, string? SortField = null, string? SortOrder = null, string? Status = null, string? CategoryId = null, decimal? MinPrice = null, decimal? MaxPrice = null) : IRequest<Result<PagedResponse<ProductDto>>>;
