using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Data;
using Application.Contracts;
using Infrastructure.Repositories;


namespace Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static void ConfigureDbContext(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
        }
            public static void ConfigureRepositories(this IServiceCollection services)
            {
                services.AddScoped<IAppUserRepo, AppUserRepo>();
                services.AddScoped<IUnitOfWork, UnitOfWork>();
            }
    }
}