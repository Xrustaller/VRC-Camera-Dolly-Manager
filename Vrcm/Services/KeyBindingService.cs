using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Threading.Tasks;
using SharpHook;
using SharpHook.Data;
using SharpHook.Reactive;
using Vrcm.Services.Base;

namespace Vrcm.Services;

[VrcmService("key_bind")]
public class KeyBindingService : VrcmServiceBase
{
    private readonly HashSet<KeyCode> _currentModifiers = new();
    private readonly SimpleReactiveGlobalHook _hook = new();
    private readonly List<Hotkey> _hotkeys = new();
    private IDisposable? _subscription;

    public override void Init()
    {
        _subscription = new CompositeDisposable(
            _hook.KeyPressed
                .Where(e => e.Data.KeyCode != KeyCode.VcUndefined)
                .Subscribe(OnKeyPressed),
            _hook.KeyReleased
                .Where(e => e.Data.KeyCode != KeyCode.VcUndefined)
                .Subscribe(OnKeyReleased)
        );

        _ = Task.Run(async () =>
        {
            try
            {
                await _hook.RunAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hook error: " + ex); // или loguru
            }
        });
    }

    private void OnKeyPressed(KeyboardHookEventArgs e)
    {
        UpdateModifiers(e.Data.KeyCode, true);

        lock (_hotkeys)
        {
            foreach (Hotkey hk in _hotkeys.Where(hk => hk.IsMatch(_currentModifiers, e.Data.KeyCode) && !hk.IsDown)
                         .ToList())
            {
                hk.IsDown = true;
                hk.Action?.Invoke();
            }
        }
    }

    private void OnKeyReleased(KeyboardHookEventArgs e)
    {
        UpdateModifiers(e.Data.KeyCode, false);
        lock (_hotkeys)
        {
            foreach (Hotkey hk in _hotkeys.Where(hk => hk.MainKey == e.Data.KeyCode).ToList()) hk.IsDown = false;
        }
    }

    private void UpdateModifiers(KeyCode key, bool down)
    {
        switch (key)
        {
            case KeyCode.VcLeftControl:
            case KeyCode.VcRightControl:
            case KeyCode.VcLeftShift:
            case KeyCode.VcRightShift:
            case KeyCode.VcLeftAlt:
            case KeyCode.VcRightAlt:
            case KeyCode.VcLeftMeta:
            case KeyCode.VcRightMeta:
                if (down)
                    _currentModifiers.Add(key);
                else
                    _currentModifiers.Remove(key);
                break;
        }
    }

    public void Register(string hotkeyString, Action action)
    {
        Hotkey parsed = Hotkey.Parse(hotkeyString);
        parsed.Action = action;
        lock (_hotkeys)
        {
            _hotkeys.Add(parsed);
        }
    }

    public void Unregister(string hotkeyString)
    {
        Hotkey parsed = Hotkey.Parse(hotkeyString);
        lock (_hotkeys)
        {
            Hotkey? item = _hotkeys.FirstOrDefault(hk =>
                hk.MainKey == parsed.MainKey && hk.Modifiers.SetEquals(parsed.Modifiers));
            if (item == null) return;

            _hotkeys.Remove(item);
        }
    }

    public override void Dispose()
    {
        base.Dispose();
        _subscription?.Dispose();
        _hook.Dispose();
        lock (_hotkeys)
        {
            _hotkeys.Clear();
        }
    }

    private class Hotkey
    {
        public HashSet<KeyCode> Modifiers { get; set; } = new();
        public KeyCode MainKey { get; set; }
        public Action? Action { get; set; }
        public bool IsDown { get; set; }

        public bool IsMatch(HashSet<KeyCode> currentMods, KeyCode key)
        {
            return key == MainKey &&
                   Modifiers.All(currentMods.Contains) &&
                   Modifiers.Count == currentMods.Count;
        }

        public override string ToString()
        {
            return string.Join("+", Modifiers.Select(KeyCodeToDisplay).Append(KeyCodeToDisplay(MainKey)));
        }

        public static Hotkey Parse(string s)
        {
            string[] parts = s.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            HashSet<KeyCode> modifiers = [];
            KeyCode mainKey = KeyCode.VcUndefined;

            foreach (string part in parts)
            {
                string p = part.ToLowerInvariant();

                switch (p)
                {
                    case "ctrl" or "lctrl":
                        modifiers.Add(KeyCode.VcLeftControl);
                        break;
                    case "rctrl":
                        modifiers.Add(KeyCode.VcRightControl);
                        break;
                    case "shift" or "lshift":
                        modifiers.Add(KeyCode.VcLeftShift);
                        break;
                    case "rshift":
                        modifiers.Add(KeyCode.VcRightShift);
                        break;
                    case "alt" or "lalt":
                        modifiers.Add(KeyCode.VcLeftAlt);
                        break;
                    case "ralt":
                        modifiers.Add(KeyCode.VcRightAlt);
                        break;
                    case "win" or "lwin":
                        modifiers.Add(KeyCode.VcLeftMeta);
                        break;
                    case "rwin":
                        modifiers.Add(KeyCode.VcRightMeta);
                        break;
                    default:
                        mainKey = TryParseKey(p);
                        break;
                }
            }

            if (mainKey == KeyCode.VcUndefined)
                throw new Exception($"Invalid or missing main key in '{s}'");

            return new Hotkey { Modifiers = modifiers, MainKey = mainKey };
        }

        private static KeyCode TryParseKey(string part)
        {
            if (Enum.TryParse(typeof(KeyCode), $"Vc{part}", true, out object? result))
                return (KeyCode)result!;

            if (part.StartsWith("f") && int.TryParse(part[1..], out int fn) && fn is >= 1 and <= 24)
                return KeyCode.VcF1 + (ushort)(fn - 1);

            if (part.StartsWith("numpad") && int.TryParse(part[6..], out int num) && num is >= 0 and <= 9)
                return KeyCode.VcNumPad0 + (ushort)num;

            if (part.Length != 1)
                return part switch
                {
                    "insert" => KeyCode.VcInsert,
                    "delete" => KeyCode.VcDelete,
                    "home" => KeyCode.VcHome,
                    "end" => KeyCode.VcEnd,
                    "pageup" => KeyCode.VcPageUp,
                    "pagedown" => KeyCode.VcPageDown,
                    "space" => KeyCode.VcSpace,
                    "tab" => KeyCode.VcTab,
                    "enter" => KeyCode.VcEnter,
                    "backspace" => KeyCode.VcBackspace,
                    "esc" or "escape" => KeyCode.VcEscape,
                    _ => KeyCode.VcUndefined
                };
            char ch = char.ToUpperInvariant(part[0]);
            return ch switch
            {
                >= 'A' and <= 'Z' => KeyCode.VcA + (ushort)(ch - 'A'),
                >= '0' and <= '9' => KeyCode.Vc0 + (ushort)(ch - '0'),
                _ => KeyCode.VcUndefined
            };
        }

        private static string KeyCodeToDisplay(KeyCode code)
        {
            return code switch
            {
                >= KeyCode.VcA and <= KeyCode.VcZ => ((char)('A' + (code - KeyCode.VcA))).ToString(),
                >= KeyCode.Vc0 and <= KeyCode.Vc9 => ((char)('0' + (code - KeyCode.Vc0))).ToString(),
                >= KeyCode.VcNumPad0 and <= KeyCode.VcNumPad9 => "NumPad" + (code - KeyCode.VcNumPad0),
                _ => code switch
                {
                    KeyCode.VcEscape => "Esc",
                    KeyCode.VcTab => "Tab",
                    KeyCode.VcEnter => "Enter",
                    KeyCode.VcBackspace => "Backspace",
                    KeyCode.VcSpace => "Space",
                    KeyCode.VcInsert => "Insert",
                    KeyCode.VcDelete => "Delete",
                    KeyCode.VcHome => "Home",
                    KeyCode.VcEnd => "End",
                    KeyCode.VcPageUp => "PageUp",
                    KeyCode.VcPageDown => "PageDown",
                    KeyCode.VcLeftControl => "LCtrl",
                    KeyCode.VcRightControl => "RCtrl",
                    KeyCode.VcLeftShift => "LShift",
                    KeyCode.VcRightShift => "RShift",
                    KeyCode.VcLeftAlt => "LAlt",
                    KeyCode.VcRightAlt => "RAlt",
                    KeyCode.VcLeftMeta => "LWin",
                    KeyCode.VcRightMeta => "RWin",
                    _ => code.ToString()
                }
            };
        }
    }
}