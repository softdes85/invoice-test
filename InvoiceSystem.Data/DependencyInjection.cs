using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using InvoiceSystem.Data.Data;
using InvoiceSystem.Data.Repositories;
using InvoiceSystem.Data.Repositories.Interfaces;

namespace InvoiceSystem.Data
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var useInMemory = configuration.GetValue<bool>("UseInMemoryDatabase");

            if (useInMemory)
            {
                services.AddDbContext<InvoiceDbContext>(options =>
                    options.UseInMemoryDatabase("InvoiceDb"));
            }
            else
            {
                services.AddDbContext<InvoiceDbContext>(options =>
                    options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
            }

            services.AddScoped<IInvoiceRepository, InvoiceRepository>();

            return services;
        }
    }
}
