using ETicaretAPI.Application;
using ETicaretAPI.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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

        [HttpGet]
        public async Task Get()
        {
            #region db'ye veri ekleme
            //await _productWriteRepository.AddRangeAsync(new()
            //{
            //    new(){Id = Guid.NewGuid(), Name= "Product1",Price=100, CreatedDate= DateTime.Now, Stock=10 },
            //    new(){Id = Guid.NewGuid(), Name= "Product2",Price=200, CreatedDate= DateTime.Now, Stock=10 },
            //    new(){Id = Guid.NewGuid(), Name= "Product3",Price=300, CreatedDate= DateTime.Now, Stock=10 },
            //});
            //var count = await _productWriteRepository.SaveAsync();
            #endregion
            #region id'den veri çekip update 
            // Product p = await _productReadRepository.GetByIdAsync("CE1B0CB0-10FE-4A37-A9A2-3A24D5D6D0D8");
            // p.Name = "deneme";
            //await _productWriteRepository.SaveAsync();
            //veri ekle
            #endregion
            #region gelen datayı tracke etmemek için
            //Product p = await _productReadRepository.GetByIdAsync("CE1B0CB0-10FE-4A37-A9A2-3A24D5D6D0D8",false);
            //p.Name = "deneme2";
            //await _productWriteRepository.SaveAsync();
            //false--> gelecek olan datayı track etme(takip etme/yapılan değişikliği sorguya dönüştürme) -->db'de herhangi bir değişiklik yapma
            //bu yapı sadece listelenecek/görüntülenecek datalar için kullanılacak--üzerinde işlem yapılması istenmeyen datalar
            #endregion
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            Product product = await _productReadRepository.GetByIdAsync(id);
            return Ok(product);
        }
    }
}