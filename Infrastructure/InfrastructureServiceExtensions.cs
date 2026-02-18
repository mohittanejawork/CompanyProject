using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Domain.Interfaces;

namespace Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Connection string is now pulled from the App.config of the starting project
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["AppDbContext"].ConnectionString;
        
        services.AddSingleton<AppDbContext>(provider => new AppDbContext(connectionString));
        
        services.AddTransient<ICompanyRepository, CompanyRepository>();
        services.AddTransient<IUserRepository, UserRepository>();
        services.AddTransient<IAccountRepository, AccountRepository>();
        
        return services;
    }
}
