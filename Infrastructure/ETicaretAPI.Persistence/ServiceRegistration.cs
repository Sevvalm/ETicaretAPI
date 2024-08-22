using Microsoft.EntityFrameworkCore;
using ETicaretAPI.Persistence.Contexts;
using ETicaretAPI.Persistence.Services;
using ETicaretAPI.Persistence.Repositories;
using ETicaretAPI.Domain.Entities.Identity;
using Microsoft.Extensions.DependencyInjection;
using ETicaretAPI.Persistence.Repositories.File;
using ETicaretAPI.Application.IRepositories.IFile;
using ETicaretAPI.Application.Abstraction.Services;
using ETicaretAPI.Application.IRepositories.IOrder;
using ETicaretAPI.Application.IRepositories.IProduct;
using ETicaretAPI.Application.IRepositories.ICustomer;
using ETicaretAPI.Application.IRepositories.IInvoiceFile;
using ETicaretAPI.Application.IRepositories.IProductImageFile;
using ETicaretAPI.Application.Abstraction.Services.Authentication;
using ETicaretAPI.Application.IRepositories.IBasket;
using ETicaretAPI.Persistence.Repositories.Basket;
using ETicaretAPI.Application.IRepositories.IBasketItem;
using ETicaretAPI.Persistence.Repositories.BasketItem;

namespace ETicaretAPI.Persistence
{
    public static class ServiceRegistration
    {
        //service registration IOC Container'ın arayüzüne bir extension fonksiyonu sağlıyor
        //bu fonksiyon üzerinden direkt IOC Container'a datalarımızı gönderebiliyoruz.

        public static void AddPersistanceService(this IServiceCollection services)
        {
            services.AddDbContext<ETicaretAPIDbContext>(options => options.UseSqlServer(Configuration.ConnectionString),ServiceLifetime.Singleton);

            services.AddIdentity<AppUser, AppRole>(options =>
            {
                options.Password.RequiredLength = 3;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
            }).AddEntityFrameworkStores<ETicaretAPIDbContext>();

            //repository ler oluşturulduktan sonra IOC Container a gönder
            services.AddScoped<IFileReadRepository, FileReadRepository>();
            services.AddScoped<IOrderReadRepository, OrderReadRepository>();
            services.AddScoped<IFileWriteRepository, FileWriteRepository>();
            services.AddScoped<IOrderWriteRepository, OrderWriteRepository>();
            services.AddScoped<IProductReadRepository, ProductReadRepository>();
            services.AddScoped<ICustomerReadRepository, CustomerReadRepository>();
            services.AddScoped<IProductWriteRepository, ProductWriteRepository>();
            services.AddScoped<ICustomerWriteRepository, CustomerWriteRepository>();
            services.AddScoped<IInvoiceFileReadRepository, InvoiceFileReadRepository>();
            services.AddScoped<IInvoiceFileWriteRepository, InvoiceFileWriteRepository>();
            services.AddScoped<IProductImageFileReadRepository, ProuductImageFileReadRepository>();
            services.AddScoped<IProductImageFileWriteRepository, ProductImageFileWriteRepository>();

            services.AddScoped<IBasketService, BasketService>();
            services.AddScoped<IBasketReadRepository, BasketReadRepository>();
            services.AddScoped<IBasketWriteRepository, BasketWriteRepository>();
            services.AddScoped<IBasketItemReadRepository, BasketItemReadRepository>();
            services.AddScoped<IBasketItemWriteRepository, BasketItemWriteRepository>();


            services.AddScoped<IAuthService,AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IExternalAuthentication, AuthService>();
            services.AddScoped<IInternalAuthentication, AuthService>();
            services.AddScoped<IOrderService, OrderService>();




            //addscope kullanılacaksa controllerda -public async Task Get()- olacak şekilde geri dönüş tipini 'Task' olarak belirtmeliyiz
            //yoksa context nesnesi dispose edilir
            //addsingleton da bu işlemi yapmaya gerek yok - public async void Get() - şeklinde controllera yazılmalı
        }
    }
}