using ETicaretAPI.Application.Consts;
using ETicaretAPI.Application.CustomAttributes;
using ETicaretAPI.Application.Enums;
using ETicaretAPI.Application.Features.Commands.BasketCommand.AddItemToBasket;
using ETicaretAPI.Application.Features.Commands.BasketCommand.RemoveBasketItem;
using ETicaretAPI.Application.Features.Commands.BasketCommand.UpdateQuantity;
using ETicaretAPI.Application.Features.Queries.BasketQuery.GetBasketItems;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ETicaretAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Admin")]
    public class BasketsController : ControllerBase
    {
        readonly IMediator _mediator;

        public BasketsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetBasketItems")]
        [AuthorizeDefinition(Menu = AuthorizeDefinitionConstants.Baskets,Definition ="Get Basket Item",ActionType = ActionType.Read)]
        public async Task<IActionResult> GetBasketItems([FromQuery]GetBasketItemsQueryRequest getBasketItemsQueryRequest) 
        {
            List<GetBasketItemsQueryResponse> response = await _mediator.Send(getBasketItemsQueryRequest);
            return Ok(response);
        }

        [HttpPost("AddItemToBasket")]
        [AuthorizeDefinition(Menu = AuthorizeDefinitionConstants.Baskets, Definition = "Add Basket Item", ActionType = ActionType.Write)]
        public async Task<IActionResult> AddItemToBasket(AddItemToBasketCommandRequest addItemToBasketCommandRequest)
        {
            AddItemToBasketCommandResponse response = await _mediator.Send(addItemToBasketCommandRequest);
            return Ok(response);
        }

        [HttpPut("UpdateQuantity")]
        [AuthorizeDefinition(Menu = AuthorizeDefinitionConstants.Baskets, Definition = "Update Quantity", ActionType = ActionType.Update)]
        public async Task<IActionResult> UpdateQuantity(UpdateQuantityCommandRequest updateQuantityCommandRequest)
        {
            UpdateQuantityCommandResponse response = await _mediator.Send(updateQuantityCommandRequest);
            return Ok(response);
        }

        [HttpDelete("{BasketItemId}")]
        [AuthorizeDefinition(Menu = AuthorizeDefinitionConstants.Baskets, Definition = "Remove Basket Item", ActionType = ActionType.Delete)]
        public async Task<IActionResult> RemoveBasketItem([FromRoute]RemoveBasketItemCommandRequest removeBasketItemCommandRequest)
        {
            RemoveBasketItemCommandResponse response = await _mediator.Send(removeBasketItemCommandRequest);
            return Ok(response);
        }
    }
}