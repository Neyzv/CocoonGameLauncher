using CocoonGameLauncher.ViewModels;
using CocoonGameLauncher.Views;
using Microsoft.Extensions.DependencyInjection;

namespace CocoonGameLauncher.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection AddServices() =>
            serviceCollection
                .AddSingleton<MainWindow>()
                .AddSingleton<MainViewModel>();
    }
}