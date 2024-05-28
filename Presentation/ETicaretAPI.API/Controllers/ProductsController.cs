using ETicaretAPI.Application.IRepositories.IProduct;
using ETicaretAPI.Application.RequestParameters;
using ETicaretAPI.Application.ViewModels.Products;
using ETicaretAPI.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Net;


namespace ETicaretAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductReadRepository _productReadRepository;
        private readonly IProductWriteRepository _productWriteRepository;
        public ProductsController(IProductReadRepository productReadRepository, IProductWriteRepository productWriteRepository)
        {
            _productReadRepository = productReadRepository;
            _productWriteRepository = productWriteRepository;
        }
        #region örnek veri ekle update asnotracking
        //[HttpGet]
        //public async Task Get()
        //{
        //    #region db'ye veri ekleme
        //    //await _productWriteRepository.AddRangeAsync(new()
        //    //{
        //    //    new(){Id = Guid.NewGuid(), Name= "Product1",Price=100, CreatedDate= DateTime.Now, Stock=10 },
        //    //    new(){Id = Guid.NewGuid(), Name= "Product2",Price=200, CreatedDate= DateTime.Now, Stock=10 },
        //    //    new(){Id = Guid.NewGuid(), Name= "Product3",Price=300, CreatedDate= DateTime.Now, Stock=10 },
        //    //});
        //    //var count = await _productWriteRepository.SaveAsync();
        //    #endregion
        //    #region id'den veri çekip update 
        //    // Product p = await _productReadRepository.GetByIdAsync("CE1B0CB0-10FE-4A37-A9A2-3A24D5D6D0D8");
        //    // p.Name = "deneme";
        //    //await _productWriteRepository.SaveAsync();
        //    //veri ekle
        //    #endregion
        //    #region gelen datayı tracke etmemek için
        //    //Product p = await _productReadRepository.GetByIdAsync("CE1B0CB0-10FE-4A37-A9A2-3A24D5D6D0D8",false);
        //    //p.Name = "deneme2";
        //    //await _productWriteRepository.SaveAsync();
        //    //false--> gelecek olan datayı track etme(takip etme/yapılan değişikliği sorguya dönüştürme) -->db'de herhangi bir değişiklik yapma
        //    //bu yapı sadece listelenecek/görüntülenecek datalar için kullanılacak--üzerinde işlem yapılması istenmeyen datalar
        //    #endregion
        //}
        #endregion

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            return Ok(_productReadRepository.GetByIdAsync(id, false));
        }

        [HttpGet("getall")]
        public async Task<IActionResult> GetAll([FromQuery] Pagination pagination)
        {
            var totalCount= _productReadRepository.GetAll(false).Count();
            var products = _productReadRepository.GetAll(false).Skip(pagination.Page * pagination.Size).Take(pagination.Size).Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                p.Stock,
                p.CreatedDate,
                p.UpdatedDate
            });
            return Ok(new
            {
                products,
                totalCount
            });
        }

        [HttpPost("CreateProduct")]
        public async Task<IActionResult> CreateProduct(VM_Create_Product model)
        {
            
            await _productWriteRepository.AddAsync(new()
            {
                Name = model.Name,
                Price = model.Price,
                Stock = model.Stock
            });
            await _productWriteRepository.SaveAsync();

            return StatusCode((int)HttpStatusCode.Created);
        }

        [HttpPut("UpdateProduct")]
        public async Task<IActionResult> UpdateProduct(VM_Update_Product model)
        {
            Product product = await _productReadRepository.GetByIdAsync(model.Id);
            product.Name = model.Name;
            product.Price = model.Price;
            product.Stock = model.Stock;
            _productWriteRepository.Update(product);
            await _productWriteRepository.SaveAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            await _productWriteRepository.Remove(id);
            await _productWriteRepository.SaveAsync();
            return Ok();
        }
    }
}