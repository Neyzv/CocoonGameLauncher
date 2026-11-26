using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CocoonGameLauncher.Core.Extensions;
using CocoonGameLauncher.Extensions;
using CocoonGameLauncher.ViewModels;
using CocoonGameLauncher.Views;
using FFmpegVideoPlayer.Core;
using Microsoft.Extensions.DependencyInjection;

namespace CocoonGameLauncher;

public partial class App : Application
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;
    
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        ServiceProvider = new ServiceCollection()
            .AddCocoonServices()
            .AddServices()
            .BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            desktop.MainWindow.Show();
        }

        base.OnFrameworkInitializationCompleted();
    }
}