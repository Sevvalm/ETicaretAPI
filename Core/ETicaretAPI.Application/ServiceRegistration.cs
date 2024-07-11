using MediatR;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace ETicaretAPI.Application
{
    public static class ServiceRegistration
    {
        //public static void AddApplicationServicesthis(this IServiceCollection collection)
        //{
        //    collection.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
        //}
            public static void AddApplicationServices(this IServiceCollection collection)
            {
            collection.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
        }
    }
}