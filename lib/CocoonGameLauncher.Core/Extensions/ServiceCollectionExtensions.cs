using Microsoft.Extensions.DependencyInjection;

namespace CocoonGameLauncher.Core.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection AddCocoonServices() =>
            serviceCollection;
    }
}