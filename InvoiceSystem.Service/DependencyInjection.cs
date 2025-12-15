using Microsoft.Extensions.DependencyInjection;
using InvoiceSystem.Core.Interfaces;
using InvoiceSystem.Service;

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
