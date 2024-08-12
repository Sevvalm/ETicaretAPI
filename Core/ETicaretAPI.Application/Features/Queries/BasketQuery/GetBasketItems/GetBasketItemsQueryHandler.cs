using ETicaretAPI.Application.Abstraction.Services;
using ETicaretAPI.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicaretAPI.Application.Features.Queries.BasketQuery.GetBasketItems
{
    public class GetBasketItemsQueryHandler : IRequestHandler<GetBasketItemsQueryRequest, List<GetBasketItemsQueryResponse>>
    {
        readonly IBasketService _basketService;

        public GetBasketItemsQueryHandler(IBasketService basketService)
        {
            _basketService = basketService;
        }

        public async Task<List<GetBasketItemsQueryResponse>> Handle(GetBasketItemsQueryRequest request, CancellationToken cancellationToken)
        {
            var basketItem = await _basketService.GetBasketItemsAsync();

            return basketItem.Select(ba => new GetBasketItemsQueryResponse {
                BasketItemId = ba.Id.ToString(),
                Price = ba.Product.Price,
                Name = ba.Product.Name,
                Quantity = ba.Quantity
            }).ToList();

        }
    }
}
