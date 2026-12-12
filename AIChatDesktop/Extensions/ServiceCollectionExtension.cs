using AIChatDesktop.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;

namespace AIChatDesktop.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddViewModel(this IServiceCollection service)
        {
            service.AddTransient<MainViewModel>();
            return service;
        }

        public static IServiceCollection AddConfig(this IServiceCollection services)
        {
            if (!File.Exists(Config.FileName))
            {
                Config newconfig = new Config();
                newconfig.Save();
            }

            IConfiguration config = new ConfigurationBuilder()
                .AddJsonFile(Config.FileName)
                .Build();

            services.Configure<Config>(config);

            return services;
        }
    }
}
