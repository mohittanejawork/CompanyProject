using Microsoft.Extensions.DependencyInjection;
using Application.Services;

namespace Application;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddTransient<CompanyService>();
        services.AddTransient<UserService>();
        services.AddTransient<AccountService>();
        
        return services;
    }
}
