using System.Diagnostics;
using System.Numerics;
using SDL3;

namespace CocoonGameLauncher.Core.Models.Gamepad;

public delegate void ButtonDownEventHandler(GamepadDevice device, SDL.GamepadButton button);
public delegate void ButtonHeldEventHandler(GamepadDevice device, SDL.GamepadButton button, TimeSpan duration);
public delegate void ButtonUpEventHandler(GamepadDevice device, SDL.GamepadButton button);

public sealed class GamepadDevice(IntPtr handle)
{
    private const string DefaultDeviceName = "Unknown Gamepad";

    private ulong _held;
    private readonly long[] _downSince = new long[64];
    
    public event ButtonDownEventHandler? ButtonDown;
    public event ButtonHeldEventHandler? ButtonHeld;
    public event ButtonUpEventHandler? ButtonUp;

    internal IntPtr Handle { get; } = handle;
    
    public string Name { get; } = SDL.GetGamepadName(handle) ?? DefaultDeviceName;

    public bool Connected
    {
        get;
        internal set
        {
            field = field && value;

            if (!field)
                ReleaseAll();
        }
        
    } = true;

    private static ulong Bit(SDL.GamepadButton b) => 1UL << (int)b;

    internal void SetButton(SDL.GamepadButton button, bool down)
    {
        if (down)
        {
            Volatile.Write(ref _downSince[(int)button], Stopwatch.GetTimestamp());
            Interlocked.Or(ref _held, Bit(button));
            ButtonDown?.Invoke(this, button);
        }
        else
        {
            Interlocked.And(ref _held, ~Bit(button));
            ButtonUp?.Invoke(this, button);
        }
    }
    
    internal void RaiseHeld()
    {
        if (!Connected)
            return;
        
        var held = Volatile.Read(ref _held);
        if (held is 0)
            return;

        var now = Stopwatch.GetTimestamp();

        while (held != 0)
        {
            var index = BitOperations.TrailingZeroCount(held);
            held &= held - 1;
            
            if (!IsDown((SDL.GamepadButton)index))
                continue;

            var since = Volatile.Read(ref _downSince[index]);
            ButtonHeld?.Invoke(this, (SDL.GamepadButton)index, Stopwatch.GetElapsedTime(since, now));
        }
    }
    
    private void ReleaseAll()
    {
        var held = Volatile.Read(ref _held);
        while (held != 0)
        {
            var index = BitOperations.TrailingZeroCount(held);
            held &= held - 1;
            SetButton((SDL.GamepadButton)index, false);
        }
    }

    public bool IsDown(SDL.GamepadButton button) =>
        Connected && (Volatile.Read(ref _held) & Bit(button)) != 0;

    public override string ToString() =>
        Name;
}