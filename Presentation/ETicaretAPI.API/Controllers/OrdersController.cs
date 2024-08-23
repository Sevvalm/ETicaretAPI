using ETicaretAPI.Application.Features.Commands.OrderCommand.CreateOrder;
using ETicaretAPI.Application.Features.Queries.OrderQuery.GetAllOrders;
using ETicaretAPI.Application.Features.Queries.OrderQuery.GetOrderById;
using ETicaretAPI.Application.Features.Queries.ProductQuery.GetAllProduct;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ETicaretAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Admin")]
    public class OrdersController : ControllerBase
    {
        readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllOrders")]
        public async Task<IActionResult> GetAllOrders([FromQuery] GetAllOrdersQueryRequest getAllOrdertQueryRequest)
        {
            GetAllOrdersQueryResponse response = await _mediator.Send(getAllOrdertQueryRequest);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById([FromRoute] GetOrderByIdQueryRequest getOrderByIdQueryRequest)
        {
            GetOrderByIdQueryResponse response = await _mediator.Send(getOrderByIdQueryRequest); 
            return Ok(response);
        }

        [HttpPost("CreateOrder")]
        public async Task<IActionResult> CreateOrder(CreateOrderCommandRequest createOrderCommandRequest)
        {
           CreateOrderCommandResponse response = await _mediator.Send(createOrderCommandRequest);
            return Ok(response);    
        }

    }
}
