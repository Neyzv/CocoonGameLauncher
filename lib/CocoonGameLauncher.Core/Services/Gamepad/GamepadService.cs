using System.Diagnostics;
using CocoonGameLauncher.Core.Models.Gamepad;
using SDL3;

namespace CocoonGameLauncher.Core.Services.Gamepad;

public sealed class GamepadService
    : IGamepadService
{
    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(4);
    
    private readonly SemaphoreSlim _semaphore = new(1,1);
    private readonly Dictionary<uint, GamepadDevice> _devices = new();
    
    private bool _initialized;
    
    private CancellationTokenSource? _cts;
    private Task? _eventManagementTask;
    
    public event Action<GamepadDevice>? GamepadConnected;
    public event Action<GamepadDevice>? GamepadDisconnected;

    private void HandleGamepadEvents(CancellationToken token)
    {
        try
        {
            if (!SDL.Init(SDL.InitFlags.Gamepad))
                throw new InvalidOperationException($"Couldn't initialize SDL: {SDL.GetError()}");
            
            while (!token.IsCancellationRequested)
            {
                var start = Stopwatch.GetTimestamp();
                
                while (SDL.PollEvent(out var e))
                {
                    switch ((SDL.EventType)e.Type)
                    {
                        case SDL.EventType.GamepadAdded:
                            GamepadAdded(e.GDevice);
                            break;

                        case SDL.EventType.GamepadRemoved:
                            GamepadRemoved(e.GDevice);
                            break;
                        
                        case SDL.EventType.GamepadButtonDown:
                        case SDL.EventType.GamepadButtonUp:
                            HandleButton(e.GButton);
                            break;

                        default:
                            continue;
                    }
                }
                
                foreach(var device in _devices.Values)
                    device.RaiseHeld();
                
                var remaining = Tick - Stopwatch.GetElapsedTime(start);
                if (remaining > TimeSpan.Zero)
                    token.WaitHandle.WaitOne(remaining);
            }
        }
        catch (Exception e)
        {
            // ignore
        }
        finally
        {
            foreach (var device in _devices.Values)
                CloseGamepad(device);
            
            _devices.Clear();
            
            SDL.QuitSubSystem(SDL.InitFlags.Gamepad);
        }
    }
    
    private void HandleButton(SDL.GamepadButtonEvent e)
    {
        if (!_devices.TryGetValue(e.Which, out var device))
            return;

        device.SetButton((SDL.GamepadButton)e.Button, e.Down);
    }

    private void GamepadAdded(SDL.GamepadDeviceEvent e)
    {
        var handle = SDL.OpenGamepad(e.Which);

        if (handle == IntPtr.Zero)
            return;
                        
        _devices[e.Which] = new GamepadDevice(handle);
        GamepadConnected?.Invoke(_devices[e.Which]);
    }

    private void CloseGamepad(GamepadDevice device)
    {
        device.Connected = false;
        
        SDL.CloseGamepad(device.Handle);
        GamepadDisconnected?.Invoke(device);
    }

    private void GamepadRemoved(SDL.GamepadDeviceEvent e)
    {
        if (!_devices.Remove(e.Which, out var device))
            return;
        
        CloseGamepad(device);
    }
    
    public void Start()
    {
        _semaphore.Wait(CancellationToken.None);

        try
        {
            if (_initialized)
                return;
            
            _cts = new CancellationTokenSource();
        
            var token = _cts.Token;
            _eventManagementTask = Task.Factory.StartNew(
                () => HandleGamepadEvents(token), CancellationToken.None,
                TaskCreationOptions.LongRunning, TaskScheduler.Default);
        
            _initialized = true;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task StopAsync()
    {
        await _semaphore.WaitAsync(CancellationToken.None);
            
        try
        {
            if (_cts is { IsCancellationRequested: false })
            {
                await _cts.CancelAsync().ConfigureAwait(false);
                _cts.Dispose();
            }
        
            _cts = null;
        
            _eventManagementTask = null;

            _initialized = false;
        }
        catch (ObjectDisposedException)
        {
            // ignore
        }
        catch (OperationCanceledException)
        {
            // ignore
        }
        finally
        {
            _semaphore.Release();
        }
    }
}