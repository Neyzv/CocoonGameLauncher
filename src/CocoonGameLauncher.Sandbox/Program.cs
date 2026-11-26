using CocoonGameLauncher.Core.Services.Gamepad;

var gamepadService = new GamepadService();
gamepadService.GamepadConnected += device =>
{
    Console.WriteLine("Connected: " + device);
    device.ButtonDown += (_, button) => Console.WriteLine("Button down: " + button);
    device.ButtonUp += (_, button) => Console.WriteLine("Button up: " + button);
    device.ButtonHeld += (_, button, _) =>
    {
        var a = 2; 
        var b = 3;
        var c = 2 + b;
        var d = 3;
    };
}; 
gamepadService.GamepadDisconnected += device => Console.WriteLine("Disconnected: " + device);
gamepadService.Start();

await Task.Delay(Timeout.Infinite);