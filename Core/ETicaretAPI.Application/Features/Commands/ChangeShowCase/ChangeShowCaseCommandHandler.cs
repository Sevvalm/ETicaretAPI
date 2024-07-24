using ETicaretAPI.Application.IRepositories.IProductImageFile;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ETicaretAPI.Application.Features.Commands.ChangeShowCase
{
    public class ChangeShowCaseCommandHandler : IRequestHandler<ChangeShowCaseCommandRequest, ChangeShowCaseCommandResponse>
    {
        readonly IProductImageFileWriteRepository _productImageFileWriteRepository;
        public ChangeShowCaseCommandHandler(IProductImageFileWriteRepository productImageFileWriteRepository)
        {
            _productImageFileWriteRepository = productImageFileWriteRepository;
        }

        public async Task<ChangeShowCaseCommandResponse> Handle(ChangeShowCaseCommandRequest request, CancellationToken cancellationToken)
        {
            var query = _productImageFileWriteRepository.Table.Include(p => p.Products).
                SelectMany(p => p.Products, (pif, p) => new
                {
                    pif,
                    p
                });
            var data = await query.FirstOrDefaultAsync(p => p.p.Id == Guid.Parse(request.ProductId) && p.pif.ShowCase);

            if (data != null)
            {
                data.pif.ShowCase = false;
            }

            var image = await query.FirstOrDefaultAsync(p => p.pif.Id == Guid.Parse(request.ImageId));
            if (image != null)
            {
                image.pif.ShowCase = true;
            }
            await _productImageFileWriteRepository.SaveAsync();
            return new();
        }
    }
}