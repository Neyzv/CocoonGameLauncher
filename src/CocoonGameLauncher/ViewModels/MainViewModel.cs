using CommunityToolkit.Mvvm.ComponentModel;

namespace CocoonGameLauncher.ViewModels;

public partial class MainViewModel
    : ObservableObject
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to Avalonia!";
    
    public MainViewModel()
}