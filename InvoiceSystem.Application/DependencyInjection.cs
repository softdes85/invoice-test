using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using FluentValidation;

namespace InvoiceSystem.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => cfg.AddProfile<Mappings.InvoiceProfile>());
            // Manually register validators if extension method fails or use assembly scanning
            // services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly()); 
            // Let's try explicit scanning or just AddValidatorsFromAssemblyContaining if available
            // But standard way is AddValidatorsFromAssembly. 
            // Maybe namespace is missing?
            // Let's try manual scanning to be safe and avoid package issues
            foreach (var validator in Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>))))
            {
                var interfaceType = validator.GetInterfaces().First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>));
                services.AddScoped(interfaceType, validator);
            }
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            return services;
        }
    }
}
