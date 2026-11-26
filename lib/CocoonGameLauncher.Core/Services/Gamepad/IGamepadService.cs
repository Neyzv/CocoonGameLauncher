using CocoonGameLauncher.Core.Models.Gamepad;

namespace CocoonGameLauncher.Core.Services.Gamepad;

public interface IGamepadService
{
    event Action<GamepadDevice>? GamepadConnected;
    event Action<GamepadDevice>? GamepadDisconnected;

    void Start();
    
    Task StopAsync();
}