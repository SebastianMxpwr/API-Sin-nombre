using IRepositoryLayer.IRepositories;
using IServiceLayer.IServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceLayer.Services;


namespace ServiceLayer
{
    public static class DependencyInyectionServiceLayer
    {
        public static IServiceCollection AddServiceLayer(this IServiceCollection services, IConfiguration configuration)
        {


            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IProductService, ProductService>();

            return services;
        }

    }
}
