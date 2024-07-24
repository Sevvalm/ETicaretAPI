using MediatR;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using ETicaretAPI.Application.Features.Queries.ProductQuery.GetAllProduct;
using ETicaretAPI.Application.Features.Queries.ProductQuery.GetByIdProduct;
using ETicaretAPI.Application.Features.Commands.ProductCommand.RemoveProduct;
using ETicaretAPI.Application.Features.Commands.ProductCommand.CreateProduct;
using ETicaretAPI.Application.Features.Commands.ProductCommand.UpdateProduct;
using ETicaretAPI.Application.Features.Queries.ProductImageFileQuery.GetProductImage;
using ETicaretAPI.Application.Features.Commands.ProductImageFileCommand.UploadProductImage;
using ETicaretAPI.Application.Features.Commands.ProductImageFileCommand.RemoveProductImage;
using Microsoft.AspNetCore.Authorization;
using ETicaretAPI.Application.Features.Commands.ChangeShowCase;

namespace ETicaretAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController] 
    public class ProductsController : ControllerBase
    {
        readonly IMediator _mediator;
        //readonly ILogger _logger; // LOGGERDA HATA VAR DEPENDENCYSİNDE
        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
            //_logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromQuery] GetByIdProductQueryRequest getByIdProductQueryRequest)
        {
            GetByIdProductQueryResponse response = await _mediator.Send(getByIdProductQueryRequest);
            return Ok(response);
        }

        [HttpGet("getall")]
        public async Task<IActionResult> GetAll([FromQuery] GetAllProductQueryRequest getAllProductQueryRequest)
        {
            GetAllProductQueryResponse response = await _mediator.Send(getAllProductQueryRequest);
            return Ok(response);
        }

        [HttpPost("CreateProduct")]
        [Authorize(AuthenticationSchemes = "Admin")]
        public async Task<IActionResult> CreateProduct(CreateProductCommandRequest createProductCommandRequest)
        {
            CreateProductCommandResponse response = await _mediator.Send(createProductCommandRequest);
            return StatusCode((int)HttpStatusCode.Created);
        }

        [HttpPut("UpdateProduct")]
        [Authorize(AuthenticationSchemes = "Admin")]
        public async Task<IActionResult> UpdateProduct(UpdateProductCommandRequest updateProductCommandRequest)
        {
            UpdateProductCommandResponse response = await _mediator.Send(updateProductCommandRequest);
            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(AuthenticationSchemes = "Admin")]
        public async Task<IActionResult> DeleteProduct([FromRoute]RemoveProductCommandRequest removeProductCommandRequest)
        {
            RemoveProductCommandResponse response = await _mediator.Send(removeProductCommandRequest);
            return Ok();
        } 
        //FromQuery olarak yazınca olmuyor!!

        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteProduct([FromRoute] Guid id)
        //{
        //    var removeProductCommandRequest = new RemoveProductCommandRequest { Id = Convert.ToString(id) };
        //    RemoveProductCommandResponse response = await _mediator.Send(removeProductCommandRequest);
        //    return Ok();
        //}
        //
        // delete işlemlerinin ikisi de çalışıyor

        [HttpPost("[action]")]
        [Authorize(AuthenticationSchemes = "Admin")]
        public async Task<IActionResult> Upload([FromQuery] UploadProductImageCommandRequest uploadProductImageCommandRequest)
        {
                uploadProductImageCommandRequest.Files = Request.Form.Files;
                UploadProductImageCommandResponse response = await _mediator.Send(uploadProductImageCommandRequest);
                return Ok();          
        }

        [HttpGet("[action]/{id}")]
        [Authorize(AuthenticationSchemes = "Admin")]
        public async Task<IActionResult> GetProductImages([FromRoute] GetProductImageFileQueryRequest getProductImageFileQueryRequest)
        {
           List<GetProductImageFileQueryResponse> response = await _mediator.Send(getProductImageFileQueryRequest);
            return Ok(response);
        }

        [HttpDelete("[action]/{Id}")]
        [Authorize(AuthenticationSchemes = "Admin")]
        public async Task<IActionResult> DeleteProductImage([FromRoute] RemoveProductImageCommandRequest removeProductImageCommandRequest, [FromQuery] string imageId)
        {
            removeProductImageCommandRequest.ImageId = imageId;
            RemoveProductImageCommandResponse response = await _mediator.Send(removeProductImageCommandRequest);
            return Ok();
        }

        [HttpGet("[action]")]
        [Authorize(AuthenticationSchemes = "Admin")]
        public async Task<IActionResult> ChangeShowCaseImage([FromQuery] ChangeShowCaseCommandRequest changeShowCaseCommandRequest)
        {
            ChangeShowCaseCommandResponse response = await _mediator.Send(changeShowCaseCommandRequest);
            return Ok(response);
        }
    }    
}