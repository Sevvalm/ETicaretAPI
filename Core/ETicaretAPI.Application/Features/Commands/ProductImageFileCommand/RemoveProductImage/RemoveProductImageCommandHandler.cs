using MediatR;
using ETicaretAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using ETicaretAPI.Application.IRepositories.IProduct;
using ETicaretAPI.Application.IRepositories.IProductImageFile;

namespace ETicaretAPI.Application.Features.Commands.ProductImageFileCommand.RemoveProductImage
{
    public class RemoveProductImageCommandHandler : IRequestHandler<RemoveProductImageCommandRequest, RemoveProductImageCommandResponse>
    {    
        readonly IProductReadRepository _productReadRepository;
        readonly IProductImageFileReadRepository _productImageReadRepository;
        readonly IProductImageFileWriteRepository _productImageFileWriteRepository;

        public RemoveProductImageCommandHandler(IProductReadRepository productReadRepository, IProductImageFileReadRepository productImageReadRepository, IProductImageFileWriteRepository productImageFileWriteRepository)
        {
            _productReadRepository = productReadRepository;
            _productImageReadRepository = productImageReadRepository;
            _productImageFileWriteRepository = productImageFileWriteRepository;
        }

        public async Task<RemoveProductImageCommandResponse> Handle(RemoveProductImageCommandRequest request, CancellationToken cancellationToken)
        {
            Product? product = await _productReadRepository.Table.Include(p => p.ProductImageFiles).FirstOrDefaultAsync(p => p.Id == Guid.Parse(request.Id));

            ProductImageFile? productImageFile = product?.ProductImageFiles.FirstOrDefault(p => p.Id == Guid.Parse(request.ImageId));

            if(productImageFile != null)
            { 
                product?.ProductImageFiles.Remove(productImageFile); 
            }
            await _productImageFileWriteRepository.SaveAsync();
            
            return new();
        }
    }
}