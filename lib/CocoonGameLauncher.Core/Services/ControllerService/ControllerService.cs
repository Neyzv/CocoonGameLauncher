using CopperPad;

namespace CocoonGameLauncher.Core.Services.ControllerService;

public sealed class ControllerService
{
    private readonly CopperControllerHost _host = new(new GameControllerControllerProvider());

    public void Init()
    {
        _host.Start();

        if (_host.GetControllers() is not { Count: > 0 } controllers)
            return;
        
        _host.Stop();
    }
}