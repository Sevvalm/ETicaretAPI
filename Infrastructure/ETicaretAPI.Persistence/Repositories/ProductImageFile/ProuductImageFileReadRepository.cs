using ETicaretAPI.Application.IRepositories.IProductImageFile;
using ETicaretAPI.Domain.Entities;
using ETicaretAPI.Persistence.Contexts;

namespace ETicaretAPI.Persistence.Repositories
{
    public class ProuductImageFileReadRepository : ReadRepository<ProductImageFile>, IProductImageFileReadRepository
    {
        public ProuductImageFileReadRepository(ETicaretAPIDbContext context) : base(context)
        {
        }
    }
}
