using Microsoft.EntityFrameworkCore;
using Store001Api.Domain.Entities;
using Store001Api.Domain.Repositories;

namespace Store001Api.Infrastructure.Persistence.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}
