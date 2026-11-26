using System;
using System.Threading;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using CocoonGameLauncher.ViewModels;

namespace CocoonGameLauncher.Views;

public partial class MainWindow : Window
{
    private static readonly Animation Spin = new()
    {
        Duration = TimeSpan.FromMilliseconds(500),
        Easing = new SineEaseOut(),
        Children =
        {
            new KeyFrame { Cue = new Cue(0), Setters = { new Setter(RotateTransform.AngleProperty, 0d) } },
            new KeyFrame { Cue = new Cue(1), Setters = { new Setter(RotateTransform.AngleProperty, 360d) } }
        }
    };

    private CancellationTokenSource? _spinCts;
    
    public MainWindow()
    {
        InitializeComponent();
        
        BackgroundVideo.MediaEnded += (_, _) =>
            Dispatcher.UIThread.Post(() =>
            {
                BackgroundVideo.Seek(0);
                BackgroundVideo.Play();
            });

        BackgroundVideo.MediaOpened += (_, _) =>
        {
            if (DataContext is not MainViewModel vm)
                return;

            vm.MediaReadyToLoad = true;
        };
    }

    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void RefreshBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        _spinCts?.Cancel();
        
        var cts = _spinCts = new CancellationTokenSource();

        try
        {
            await Spin.RunAsync(RefreshIcon, cts.Token);
        }
        catch (OperationCanceledException)
        {
            // ignore
        }
        finally
        {
            if (_spinCts == cts)
                _spinCts = null;
            cts.Dispose();
        }
    }
}