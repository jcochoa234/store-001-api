using Store001Api.Domain.Entities;

namespace Store001Api.Application.Features.Categories.DTOs;

public static class CategoryMappings
{
    public static CategoryDto ToDto(this Category category)
    {
        return new CategoryDto(
            category.Id,
            category.Name,
            category.Description,
            category.Status
        );
    }
}
