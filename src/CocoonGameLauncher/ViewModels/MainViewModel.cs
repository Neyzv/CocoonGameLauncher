using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using Avalonia.Threading;
using CocoonGameLauncher.Core.Models.Game;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CocoonGameLauncher.ViewModels;

public partial class MainViewModel
    : ObservableObject
{
    private const string BackgroundVideoSubPath = "Assets/Videos";
    
    [ObservableProperty] public partial string CurrentTime { get; private set; } = null!;

    [ObservableProperty] public partial string? VideoSource { get; private set; }

    public ObservableCollection<GameInformation> Games { get; } = [ new GameInformation("A"), new GameInformation("B"), new GameInformation("C"), new GameInformation("D"),  new GameInformation("E"), new GameInformation("F"),  new GameInformation("G"), new GameInformation("H")];
    
    [ObservableProperty] public partial GameInformation? SelectedGame { get; set; }

    public bool MediaReadyToLoad { get; set; } = true;

    public MainViewModel()
    {
        _ = ActualizeCurrentTime();
        DispatcherTimer.Run(ActualizeCurrentTime, TimeSpan.FromSeconds(1));
        AssignRandomVideoSource();
    }

    [RelayCommand]
    private void AssignRandomVideoSource()
    {
        var videos = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, BackgroundVideoSubPath), "*.mp4").ToList();

        if (VideoSource is not null)
        {
            videos.Remove(VideoSource);
        }

        MediaReadyToLoad = false;
        VideoSource = videos.Count is 0 ? string.Empty : videos[Random.Shared.Next(videos.Count)];
    }
    
    private bool ActualizeCurrentTime()
    {
        CurrentTime = DateTime.Now.ToString("HH:mm", CultureInfo.InvariantCulture);
        return true;
    }
}