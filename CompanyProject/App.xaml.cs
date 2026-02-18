using Application.Services;
using Domain.Interfaces;
using Infrastructure;
using Application;
using Microsoft.Extensions.DependencyInjection;
using Presentation.ViewModels;
using System;
using System.Windows;

namespace Presentation
{
    public partial class App : System.Windows.Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            ServiceProvider = serviceCollection.BuildServiceProvider();

            var mainViewModel = ServiceProvider.GetRequiredService<MainViewModel>();
            mainViewModel.CurrentView = ServiceProvider.GetRequiredService<StartViewModel>();

            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Infrastructure & Application
            services.AddInfrastructure();
            services.AddApplication();

            // Presentation
            services.AddSingleton<MainViewModel>();
            services.AddTransient<StartViewModel>();
            services.AddTransient<CreateCompanyViewModel>();
            services.AddTransient<LoadCompanyViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<CreateUserViewModel>();
            services.AddTransient<LoadUserViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<CreateAccountViewModel>();
            services.AddTransient<LoadAccountViewModel>();
            
            services.AddTransient<MainWindow>();
        }
    }
}
