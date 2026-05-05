using Microsoft.EntityFrameworkCore;
using Store001Api.Domain.Entities;
using Store001Api.Domain.Repositories;

namespace Store001Api.Infrastructure.Persistence.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}
