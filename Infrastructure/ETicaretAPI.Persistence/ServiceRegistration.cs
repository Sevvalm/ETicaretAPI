using Microsoft.Extensions.DependencyInjection;
using ETicaretAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using ETicaretAPI.Persistence.Repositories;
using ETicaretAPI.Application.IRepositories.ICustomer;
using ETicaretAPI.Application.IRepositories.IOrder;
using ETicaretAPI.Application.IRepositories.IProduct;
using ETicaretAPI.Application.IRepositories.IFile;
using ETicaretAPI.Persistence.Repositories.File;
using ETicaretAPI.Application.IRepositories.IProductImageFile;
using ETicaretAPI.Application.IRepositories.IInvoiceFile;
using ETicaretAPI.Domain.Entities.Identity;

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
            services.AddScoped<ICustomerWriteRepository, CustomerWriteRepository>();
            services.AddScoped<ICustomerReadRepository, CustomerReadRepository>();
            services.AddScoped<IOrderReadRepository, OrderReadRepository>();
            services.AddScoped<IOrderWriteRepository, OrderWriteRepository>();
            services.AddScoped<IProductReadRepository, ProductReadRepository>();
            services.AddScoped<IProductWriteRepository, ProductWriteRepository>();
            services.AddScoped<IFileReadRepository, FileReadRepository>();
            services.AddScoped<IFileWriteRepository, FileWriteRepository>();
            services.AddScoped<IProductImageFileReadRepository, ProuductImageFileReadRepository>();
            services.AddScoped<IProductImageFileWriteRepository, ProductImageFileWriteRepository>();
            services.AddScoped<IInvoiceFileReadRepository, InvoiceFileReadRepository>();
            services.AddScoped<IInvoiceFileWriteRepository, InvoiceFileWriteRepository>();

            //addscope kullanılacaksa controllerda -public async Task Get()- olacak şekilde geri dönüş tipini 'Task' olarak belirtmeliyiz
            //yoksa context nesnesi dispose edilir
            //addsingleton da bu işlemi yapmaya gerek yok - public async void Get() - şeklinde controllera yazılmalı
        }
    }
}