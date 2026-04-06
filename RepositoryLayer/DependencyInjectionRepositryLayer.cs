

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Repositories;
using IRepositoryLayer.IRepositories;
using IRepositoryLayer.IRepositories.Tasking;
using RepositoryLayer.Repositories.Tasking;

namespace RepositoryLayer
{
    public static class DependencyInjectionRepositryLayer
    {
        public static IServiceCollection AddRepositoryLayer(this IServiceCollection services, IConfiguration configuration)
        {

            var connectionString = configuration.GetConnectionString("DBConnection");

            services.AddScoped<IUserRepository>(sp => new UserRepository(connectionString));
            services.AddScoped<IProductRepository>(sp => new ProductRepository(connectionString));
            services.AddScoped<ITaskingRepository>(sp => new TaskingRepository(connectionString));
            services.AddScoped<ICategoryRepository>(sp => new CategoryRepository(connectionString));

            return services;
        }
    }
}
