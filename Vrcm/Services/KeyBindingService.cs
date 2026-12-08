using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using SharpHook;
using SharpHook.Data;
using SharpHook.Reactive;
using Vrcm.Services.Base;
using Vrcm.Utility;

namespace Vrcm.Services;

[VrcmService("key_bind")]
public class KeyBindingService : VrcmServiceBase
{
    private const EventMask ShortcutModifiers = EventMask.Ctrl | EventMask.Shift | EventMask.Alt | EventMask.Meta;
    private static readonly KeyCode[] ModifierKeys =
    [
        KeyCode.VcLeftControl, KeyCode.VcRightControl, KeyCode.VcLeftShift, KeyCode.VcRightShift,
        KeyCode.VcLeftAlt, KeyCode.VcRightAlt, KeyCode.VcLeftMeta, KeyCode.VcRightMeta
    ];

    private readonly object _gate = new();
    private readonly HashSet<KeyCode> _pressedKeys = [];
    private readonly HashSet<KeyCode> _capturedKeys = [];
    private readonly Dictionary<Hotkey, Action> _bindings = [];
    private Dictionary<Hotkey, Action> _presetBindings = [];
    private ReactiveGlobalHook? _hook;
    private IDisposable? _subscription;
    private ShortcutCapture? _capture;
    private KeyCode _standaloneModifier = KeyCode.VcUndefined;
    private bool _standaloneModifierWasCaptured;

    public override void Init()
    {
        lock (_gate)
        {
            if (_hook is not null)
                return;

            ReactiveGlobalHook hook = new();
            _hook = hook;
            _subscription = new CompositeDisposable(
                hook.KeyPressed.Subscribe(e =>
                {
                    if (OnKeyPressed(hook, e.Data.KeyCode, e.RawEvent.Mask))
                        e.SuppressEvent = true;
                }),
                hook.KeyReleased.Subscribe(e =>
                {
                    if (OnKeyReleased(hook, e.Data.KeyCode))
                        e.SuppressEvent = true;
                }));
            _ = RunHookAsync(hook);
        }
    }

    private async Task RunHookAsync(ReactiveGlobalHook hook)
    {
        try
        {
            await hook.RunAsync(GlobalHookType.Keyboard, useBackgroundThread: true).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            lock (_gate)
            {
                if (ReferenceEquals(_hook, hook))
                {
                    _capture?.Completion.TrySetResult(null);
                    LogManager.ErrorLog(exception, "KeyBinding");
                }
            }
        }
    }

    internal async Task<string?> CaptureShortcutAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ShortcutCapture capture = new(new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously),
            cancellationToken);
        lock (_gate)
        {
            if (_hook is not { IsRunning: true })
                throw new InvalidOperationException("Keyboard capture is unavailable.");

            _capture?.Completion.TrySetResult(null);
            _capture = capture;
        }

        try
        {
            return await capture.Completion.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            lock (_gate)
            {
                if (ReferenceEquals(_capture, capture))
                    _capture = null;
            }
        }
    }

    private bool OnKeyPressed(ReactiveGlobalHook hook, KeyCode key, EventMask mask)
    {
        Action? action;
        lock (_gate)
        {
            if (!ReferenceEquals(_hook, hook) || key == KeyCode.VcUndefined)
                return false;

            if (!_pressedKeys.Add(key))
                return _capturedKeys.Contains(key);

            EventMask modifiers = mask & ShortcutModifiers;
            EventMask modifier = ModifierBit(key);
            _standaloneModifier = KeyCode.VcUndefined;
            if (modifier != 0)
            {
                if (_pressedKeys.Count == 1 && (modifiers & ~modifier) == 0)
                {
                    _standaloneModifier = key;
                    _standaloneModifierWasCaptured = _capture is { Cancellation.IsCancellationRequested: false };
                }
                return false;
            }

            if (_capture is { Cancellation.IsCancellationRequested: false } capture)
            {
                _capturedKeys.Add(key);
                bool canceled = key == KeyCode.VcEscape && modifiers == 0;
                string? shortcut = canceled ? null : FormatShortcut(key, modifiers);
                if (canceled || shortcut is not null)
                {
                    _capture = null;
                    capture.Completion.TrySetResult(shortcut);
                }

                return true;
            }

            action = GetAction(new Hotkey(key, modifiers));
        }

        InvokeShortcut(action);
        return false;
    }

    private static void InvokeShortcut(Action? action)
    {
        try
        {
            action?.Invoke();
        }
        catch (Exception exception)
        {
            LogManager.ErrorLog(exception, "KeyBinding");
        }
    }

    private bool OnKeyReleased(ReactiveGlobalHook hook, KeyCode key)
    {
        Action? action = null;
        bool suppress;
        lock (_gate)
        {
            if (!ReferenceEquals(_hook, hook))
                return false;

            _pressedKeys.Remove(key);
            suppress = _capturedKeys.Remove(key);
            // A modifier is standalone only if no other key was pressed before its release.
            if (_standaloneModifier == key && key != KeyCode.VcUndefined)
            {
                _standaloneModifier = KeyCode.VcUndefined;
                if (_capture is { Cancellation.IsCancellationRequested: false } capture)
                {
                    _capture = null;
                    capture.Completion.TrySetResult(ModifierName(key));
                }
                else if (!_standaloneModifierWasCaptured)
                {
                    action = GetAction(new Hotkey(key, 0));
                }
            }
        }

        InvokeShortcut(action);
        return suppress;
    }

    public void Register(string hotkeyString, Action action)
    {
        Hotkey hotkey = Parse(hotkeyString);
        lock (_gate)
        {
            if (!_bindings.TryAdd(hotkey, action))
                throw new ArgumentException($"Shortcut '{hotkeyString}' is already assigned.", nameof(hotkeyString));
        }
    }

    public void Unregister(string hotkeyString)
    {
        Hotkey hotkey = Parse(hotkeyString);
        lock (_gate)
            _bindings.Remove(hotkey);
    }

    internal bool IsRegistered(Hotkey key)
    {
        lock (_gate)
            return _bindings.ContainsKey(key);
    }

    internal void ReplacePresetBindings(IEnumerable<(Hotkey Key, Action Action)> bindings)
    {
        Dictionary<Hotkey, Action> replacement = bindings.ToDictionary(binding => binding.Key, binding => binding.Action);
        lock (_gate)
            _presetBindings = replacement;
    }

    private Action? GetAction(Hotkey key) => _bindings.GetValueOrDefault(key) ?? _presetBindings.GetValueOrDefault(key);

    public override void Exit()
    {
        ReactiveGlobalHook? hook;
        IDisposable? subscription;
        lock (_gate)
        {
            hook = _hook;
            subscription = _subscription;
            _hook = null;
            _subscription = null;
            _pressedKeys.Clear();
            _capturedKeys.Clear();
            _standaloneModifier = KeyCode.VcUndefined;
            _standaloneModifierWasCaptured = false;
            _capture?.Completion.TrySetResult(null);
            _capture = null;
            _bindings.Clear();
            _presetBindings.Clear();
        }

        subscription?.Dispose();
        hook?.Dispose();
    }

    public override void Dispose() => Exit();

    private static Hotkey Parse(string shortcut)
    {
        if (TryParse(shortcut, out Hotkey hotkey))
            return hotkey;

        throw new ArgumentException($"Invalid shortcut '{shortcut}'.", nameof(shortcut));
    }

    internal static bool TryParse(string shortcut, out Hotkey hotkey)
    {
        hotkey = default;
        if (string.IsNullOrWhiteSpace(shortcut))
            return false;

        KeyCode mainKey = KeyCode.VcUndefined;
        EventMask modifiers = 0;
        string[] parts = shortcut.Split('+', StringSplitOptions.TrimEntries);
        foreach (string part in parts)
        {
            KeyCode key = part.ToLowerInvariant() switch
            {
                "ctrl" or "lctrl" => KeyCode.VcLeftControl,
                "rctrl" => KeyCode.VcRightControl,
                "shift" or "lshift" => KeyCode.VcLeftShift,
                "rshift" => KeyCode.VcRightShift,
                "alt" or "lalt" => KeyCode.VcLeftAlt,
                "ralt" => KeyCode.VcRightAlt,
                "win" or "lwin" => KeyCode.VcLeftMeta,
                "rwin" => KeyCode.VcRightMeta,
                "esc" => KeyCode.VcEscape,
                _ => part.All(char.IsLetterOrDigit) &&
                     Enum.TryParse($"Vc{part}", true, out KeyCode parsed) && Enum.IsDefined(parsed)
                    ? parsed : KeyCode.VcUndefined
            };

            if (key == KeyCode.VcUndefined)
                return false;

            EventMask modifier = ModifierBit(key);
            if (modifier != 0 && parts.Length > 1)
            {
                if ((modifiers & modifier) != 0)
                    return false;
                modifiers |= modifier;
            }
            else
            {
                if (mainKey != KeyCode.VcUndefined)
                    return false;
                mainKey = key;
            }
        }

        if (mainKey == KeyCode.VcUndefined)
            return false;

        hotkey = new Hotkey(mainKey, modifiers);
        return true;
    }

    private static string? FormatShortcut(KeyCode key, EventMask modifiers)
    {
        string keyName = key.ToString();
        if (!keyName.StartsWith("Vc", StringComparison.Ordinal))
            return null;

        string shortcut = string.Join("+", ModifierKeys
            .Where(modifier => (modifiers & ModifierBit(modifier)) != 0)
            .Select(ModifierName)
            .Append(keyName[2..]));

        return TryParse(shortcut, out _) ? shortcut : null;
    }

    private static string ModifierName(KeyCode key) => key switch
    {
        KeyCode.VcLeftControl => "Ctrl",
        KeyCode.VcRightControl => "RCtrl",
        KeyCode.VcLeftShift => "Shift",
        KeyCode.VcRightShift => "RShift",
        KeyCode.VcLeftAlt => "Alt",
        KeyCode.VcRightAlt => "RAlt",
        KeyCode.VcLeftMeta => "Win",
        KeyCode.VcRightMeta => "RWin",
        _ => throw new ArgumentOutOfRangeException(nameof(key))
    };

    private static EventMask ModifierBit(KeyCode key) => key switch
    {
        KeyCode.VcLeftControl => EventMask.LeftCtrl,
        KeyCode.VcRightControl => EventMask.RightCtrl,
        KeyCode.VcLeftShift => EventMask.LeftShift,
        KeyCode.VcRightShift => EventMask.RightShift,
        KeyCode.VcLeftAlt => EventMask.LeftAlt,
        KeyCode.VcRightAlt => EventMask.RightAlt,
        KeyCode.VcLeftMeta => EventMask.LeftMeta,
        KeyCode.VcRightMeta => EventMask.RightMeta,
        _ => 0
    };

    internal readonly record struct Hotkey(KeyCode Key, EventMask Modifiers);

    private sealed record ShortcutCapture(TaskCompletionSource<string?> Completion, CancellationToken Cancellation);
}
