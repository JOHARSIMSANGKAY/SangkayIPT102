using Framework.Data;
using Framework.Repositories;
using Framework.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SupplierManagement.ViewModels;
using SupplierManagement.Views;
using System;
using System.IO;
using System.Windows;

namespace SupplierManagement
{
    public partial class App : Application
    {
        public static IServiceProvider Services { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            var serviceCollection = new ServiceCollection();
            serviceCollection.AddSingleton<IConfiguration>(config);

            serviceCollection.AddSingleton<AppDbContext>();
            serviceCollection.AddSingleton<ISupplierRepository, SupplierRepository>();
            serviceCollection.AddSingleton<ISupplierService, SupplierService>();

            serviceCollection.AddSingleton<MainViewModel>();
            serviceCollection.AddSingleton<MainWindow>();

            Services = serviceCollection.BuildServiceProvider();

            var main = Services.GetRequiredService<MainWindow>();
            main.Show();
        }
    }
}