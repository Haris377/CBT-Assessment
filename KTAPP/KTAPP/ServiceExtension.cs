using KT.DAL.Models;
using KT_IRepository;
using KT_Repository;
using Microsoft.EntityFrameworkCore;

namespace KT_APP
{
    public static class ServiceExtension
    {
        public static void ConfigureSqlContext(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<KTAppDbContext>(opts =>
            opts.UseSqlServer(configuration.GetConnectionString("sqlConnection")));
        }
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICommonDataRepository, CommonDataRepository>();
            services.AddScoped<IDashboardRepository, DashboardRepository>();
            return services;
        }
    }
}
