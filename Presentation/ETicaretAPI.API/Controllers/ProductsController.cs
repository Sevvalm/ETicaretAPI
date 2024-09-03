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
using ETicaretAPI.Application.CustomAttributes;
using ETicaretAPI.Application.Consts;
using ETicaretAPI.Application.Enums;

namespace ETicaretAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        readonly IMediator _mediator;       
        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        [AuthorizeDefinition(Menu =AuthorizeDefinitionConstants.Products, Definition = "Get By Products Id", ActionType =ActionType.Read)]
        public async Task<IActionResult> Get([FromQuery] GetByIdProductQueryRequest getByIdProductQueryRequest)
        {
            GetByIdProductQueryResponse response = await _mediator.Send(getByIdProductQueryRequest);
            return Ok(response);
        }

        [HttpGet("getall")]
        [AuthorizeDefinition(Menu = AuthorizeDefinitionConstants.Products, Definition = "Get All Products", ActionType = ActionType.Read)]
        public async Task<IActionResult> GetAll([FromQuery] GetAllProductQueryRequest getAllProductQueryRequest)
        {
            GetAllProductQueryResponse response = await _mediator.Send(getAllProductQueryRequest);
            return Ok(response);
        }

        [HttpPost("CreateProduct")]
        [Authorize(AuthenticationSchemes = "Admin")]
        [AuthorizeDefinition(Menu = AuthorizeDefinitionConstants.Products, Definition = "Create Products", ActionType = ActionType.Write)]
        public async Task<IActionResult> CreateProduct(CreateProductCommandRequest createProductCommandRequest)
        {
            CreateProductCommandResponse response = await _mediator.Send(createProductCommandRequest);
            return StatusCode((int)HttpStatusCode.Created);
        }

        [HttpPut("UpdateProduct")]
        [Authorize(AuthenticationSchemes = "Admin")]
        [AuthorizeDefinition(Menu = AuthorizeDefinitionConstants.Products, Definition = "Update Products", ActionType = ActionType.Update)]
        public async Task<IActionResult> UpdateProduct(UpdateProductCommandRequest updateProductCommandRequest)
        {
            UpdateProductCommandResponse response = await _mediator.Send(updateProductCommandRequest);
            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(AuthenticationSchemes = "Admin")]
        [AuthorizeDefinition(Menu = AuthorizeDefinitionConstants.Products, Definition = "Remove Product", ActionType = ActionType.Delete)]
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
        [AuthorizeDefinition(Menu = AuthorizeDefinitionConstants.Products, Definition = "Upload Product Image", ActionType = ActionType.Write)]
        public async Task<IActionResult> Upload([FromQuery] UploadProductImageCommandRequest uploadProductImageCommandRequest)
        {
                uploadProductImageCommandRequest.Files = Request.Form.Files;
                UploadProductImageCommandResponse response = await _mediator.Send(uploadProductImageCommandRequest);
                return Ok();          
        }

        [HttpGet("[action]/{id}")]
        [Authorize(AuthenticationSchemes = "Admin")]
        [AuthorizeDefinition(Menu = AuthorizeDefinitionConstants.Products, Definition = "Get Product Images", ActionType = ActionType.Read)]
        public async Task<IActionResult> GetProductImages([FromRoute] GetProductImageFileQueryRequest getProductImageFileQueryRequest)
        {
           List<GetProductImageFileQueryResponse> response = await _mediator.Send(getProductImageFileQueryRequest);
            return Ok(response);
        }

        [HttpDelete("[action]/{Id}")]
        [Authorize(AuthenticationSchemes = "Admin")]
        [AuthorizeDefinition(Menu = AuthorizeDefinitionConstants.Products, Definition = "Remove Product Image", ActionType = ActionType.Delete)]
        public async Task<IActionResult> DeleteProductImage([FromRoute] RemoveProductImageCommandRequest removeProductImageCommandRequest, [FromQuery] string imageId)
        {
            removeProductImageCommandRequest.ImageId = imageId;
            RemoveProductImageCommandResponse response = await _mediator.Send(removeProductImageCommandRequest);
            return Ok();
        }

        [HttpGet("[action]")]
        [Authorize(AuthenticationSchemes = "Admin")]
        [AuthorizeDefinition(Menu = AuthorizeDefinitionConstants.Products, Definition = "Change Show Chase Image", ActionType = ActionType.Update)]
        public async Task<IActionResult> ChangeShowCaseImage([FromQuery] ChangeShowCaseCommandRequest changeShowCaseCommandRequest)
        {
            ChangeShowCaseCommandResponse response = await _mediator.Send(changeShowCaseCommandRequest);
            return Ok(response);
        }
    }    
}