using Microsoft.Extensions.DependencyInjection;
using InvoiceSystem.Service;
using InvoiceSystem.Service.Interfaces;

namespace InvoiceSystem.Service
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServiceLayer(this IServiceCollection services)
        {
            services.AddScoped<IInvoiceService, InvoiceService>();
            return services;
        }
    }
}
