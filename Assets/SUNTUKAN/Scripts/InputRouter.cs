using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Suntukan
{
    public enum ControlAction { Move, Jump, Crouch, Light, Heavy, Kick, Special, Block, Grab, Pause, Confirm, Back, Tag, Assist, Ultimate, Dash, Taunt }
    public enum DeviceChoice { Keyboard, Gamepad }

    public sealed class PlayerControls : IDisposable
    {
        readonly int slot;
        readonly InputActionMap map;
        readonly Dictionary<ControlAction, InputAction> actions = new Dictionary<ControlAction, InputAction>();
        int keyboardId = -1;
        public DeviceChoice choice { get; private set; }
        public int gamepadId { get; private set; }
        public Gamepad gamepad => InputSystem.GetDeviceById(gamepadId) as Gamepad;
        public string DeviceName => choice == DeviceChoice.Keyboard ? "KEYBOARD" : gamepad == null ? "CONTROLLER DISCONNECTED" : gamepad.displayName.ToUpperInvariant();
        public string Prompt => choice == DeviceChoice.Keyboard ? "ENTER" : IsPlayStation ? "CROSS" : "A";
        public bool IsPlayStation => choice == DeviceChoice.Gamepad && gamepad != null &&
            (gamepad.displayName.ToLowerInvariant().Contains("dual") || gamepad.displayName.ToLowerInvariant().Contains("playstation") ||
             (gamepad.layout ?? "").ToLowerInvariant().Contains("dual") || (gamepad.description.manufacturer ?? "").ToLowerInvariant().Contains("sony"));

        public PlayerControls(int slot, DeviceChoice choice, Gamepad pad = null)
        {
            this.slot = slot;
            map = new InputActionMap("P" + (slot + 1));
            AddActions();
            Configure(choice, pad);
        }
        void AddActions()
        {
            string p = slot == 0 ? "<Keyboard>/a" : "<Keyboard>/leftArrow";
            string q = slot == 0 ? "<Keyboard>/d" : "<Keyboard>/rightArrow";
            var move = map.AddAction("Move", InputActionType.Value);
            move.AddCompositeBinding("1DAxis").With("Negative", p).With("Positive", q);
            move.AddBinding("<Gamepad>/leftStick/x").WithProcessor("axisDeadzone(min=0.22)");
            move.AddBinding("<Gamepad>/dpad/x");
            actions[ControlAction.Move] = move;
            Bind(ControlAction.Jump, slot == 0 ? "<Keyboard>/w" : "<Keyboard>/upArrow", "<Gamepad>/dpad/up", "<Gamepad>/leftStick/up");
            Bind(ControlAction.Crouch, slot == 0 ? "<Keyboard>/s" : "<Keyboard>/downArrow", "<Gamepad>/dpad/down", "<Gamepad>/leftStick/down");
            Bind(ControlAction.Light, slot == 0 ? "<Keyboard>/f" : "<Keyboard>/numpad1", "<Gamepad>/buttonWest");
            Bind(ControlAction.Heavy, slot == 0 ? "<Keyboard>/g" : "<Keyboard>/numpad2", "<Gamepad>/buttonNorth");
            Bind(ControlAction.Kick, slot == 0 ? "<Keyboard>/h" : "<Keyboard>/numpad3", "<Gamepad>/buttonEast");
            Bind(ControlAction.Special, slot == 0 ? "<Keyboard>/t" : "<Keyboard>/numpad0", "<Gamepad>/buttonSouth");
            Bind(ControlAction.Block, slot == 0 ? "<Keyboard>/leftShift" : "<Keyboard>/numpad4", "<Gamepad>/leftShoulder");
            Bind(ControlAction.Grab, slot == 0 ? "<Keyboard>/v" : "<Keyboard>/numpad8", "<Gamepad>/rightStickPress");
            Bind(ControlAction.Tag, slot == 0 ? "<Keyboard>/q" : "<Keyboard>/numpad5", "<Gamepad>/rightShoulder");
            Bind(ControlAction.Assist, slot == 0 ? "<Keyboard>/e" : "<Keyboard>/numpad6", "<Gamepad>/leftTrigger");
            Bind(ControlAction.Ultimate, slot == 0 ? "<Keyboard>/r" : "<Keyboard>/numpad7", "<Gamepad>/rightTrigger");
            Bind(ControlAction.Dash, slot == 0 ? "<Keyboard>/leftCtrl" : "<Keyboard>/rightCtrl", "<Gamepad>/leftStickPress");
            Bind(ControlAction.Taunt, slot == 0 ? "<Keyboard>/c" : "<Keyboard>/numpad9", "<Gamepad>/select");
            Bind(ControlAction.Pause, slot == 0 ? "<Keyboard>/escape" : "<Keyboard>/numpadEnter", "<Gamepad>/start");
            Bind(ControlAction.Confirm, slot == 0 ? "<Keyboard>/enter" : "<Keyboard>/numpadEnter", "<Gamepad>/buttonSouth");
            Bind(ControlAction.Back, slot == 0 ? "<Keyboard>/backspace" : "<Keyboard>/delete", "<Gamepad>/buttonEast");
        }
        void Bind(ControlAction action, string keyboard, params string[] padPaths)
        {
            var input = map.AddAction(action.ToString(), InputActionType.Button);
            input.AddBinding(keyboard);
            foreach (string path in padPaths) input.AddBinding(path);
            actions[action] = input;
        }
        string PrefKey => "SUNTUKAN_V2_BINDINGS_P" + slot;
        public void ResetDefaults() { map.RemoveAllBindingOverrides(); Save(); }
        public void Save() { PlayerPrefs.SetString(PrefKey, map.SaveBindingOverridesAsJson()); PlayerPrefs.Save(); }
        public string ConflictWarning(PlayerControls other)
        {
            var used = new Dictionary<string, string>();
            foreach (var entry in actions)
            {
                if (entry.Key == ControlAction.Confirm || entry.Key == ControlAction.Back) continue;
                foreach (var binding in entry.Value.bindings)
                {
                    string path = binding.effectivePath;
                    if (binding.isComposite || string.IsNullOrEmpty(path) || !path.StartsWith(choice == DeviceChoice.Keyboard ? "<Keyboard>" : "<Gamepad>")) continue;
                    if (used.TryGetValue(path, out var previous) && previous != entry.Key.ToString()) return "CONFLICT: " + previous + " / " + entry.Key;
                    used[path] = entry.Key.ToString();
                    if (other == null || choice != DeviceChoice.Keyboard || other.choice != choice) continue;
                    foreach (var foreign in other.actions)
                    {
                        if (foreign.Key == ControlAction.Confirm || foreign.Key == ControlAction.Back) continue;
                        foreach (var b in foreign.Value.bindings)
                            if (!b.isComposite && b.effectivePath == path) return "SHARED KEY: P1 / P2 " + path.Replace("<Keyboard>/", "").ToUpperInvariant();
                    }
                }
            }
            return "";
        }
        public void Configure(DeviceChoice choice, Gamepad pad)
        {
            this.choice = choice;
            gamepadId = pad == null ? -1 : pad.deviceId;
            map.Disable();
            var device = choice == DeviceChoice.Keyboard ? (InputDevice)Keyboard.current : pad;
            keyboardId = choice==DeviceChoice.Keyboard && Keyboard.current!=null?Keyboard.current.deviceId:-1;
            map.devices = device == null ? new InputDevice[0] : new[] { device };
            string json = PlayerPrefs.GetString(PrefKey, "");
            map.RemoveAllBindingOverrides();
            if (!string.IsNullOrEmpty(json)) map.LoadBindingOverridesFromJson(json);
            map.Enable();
        }
        public void Reconnect(Gamepad pad)
        {
            if (choice != DeviceChoice.Gamepad || pad == null) return;
            gamepadId = pad.deviceId;
            map.Disable(); map.devices = new InputDevice[] { pad }; map.Enable();
        }
        public void RefreshKeyboard()
        {
            if(choice!=DeviceChoice.Keyboard || Keyboard.current==null || Keyboard.current.deviceId==keyboardId)return;
            keyboardId=Keyboard.current.deviceId;map.Disable();map.devices=new InputDevice[]{Keyboard.current};map.Enable();
        }
        public float Move => actions[ControlAction.Move].ReadValue<float>();
        public bool Pressed(ControlAction action) => actions[action].WasPressedThisFrame();
        public bool Held(ControlAction action) => actions[action].IsPressed();
        public string MoveBindingLabel(bool secondary)
        {
            var action = actions[ControlAction.Move];
            int index = choice == DeviceChoice.Keyboard ? (secondary ? 2 : 1) : (secondary ? 4 : 3);
            return action.GetBindingDisplayString(index).ToUpperInvariant();
        }
        public string BindingLabel(ControlAction action)
        {
            var input = actions[action];
            int index = action == ControlAction.Move ? 1 : choice == DeviceChoice.Keyboard ? 0 : 1;
            if (choice == DeviceChoice.Gamepad && action == ControlAction.Move) index = 3;
            if (index >= input.bindings.Count) return "—";
            if (choice == DeviceChoice.Gamepad && string.IsNullOrEmpty(input.bindings[index].overridePath))
            {
                bool ps = IsPlayStation;
                switch (action)
                {
                    case ControlAction.Move: return "LEFT STICK / D-PAD";
                    case ControlAction.Jump: return "UP";
                    case ControlAction.Crouch: return "DOWN";
                    case ControlAction.Light: return ps ? "SQUARE" : "X";
                    case ControlAction.Heavy: return ps ? "TRIANGLE" : "Y";
                    case ControlAction.Kick: return ps ? "CIRCLE" : "B";
                    case ControlAction.Special: case ControlAction.Confirm: return ps ? "CROSS" : "A";
                    case ControlAction.Block: return ps ? "L1" : "LB";
                    case ControlAction.Grab: return "R3";
                    case ControlAction.Tag: return ps ? "R1" : "RB";
                    case ControlAction.Assist: return ps ? "L2" : "LT";
                    case ControlAction.Ultimate: return ps ? "R2" : "RT";
                    case ControlAction.Dash: return "L3";
                    case ControlAction.Taunt: return ps ? "SHARE" : "VIEW";
                    case ControlAction.Pause: return ps ? "OPTIONS" : "MENU";
                    case ControlAction.Back: return ps ? "CIRCLE" : "B";
                }
            }
            return input.GetBindingDisplayString(index).ToUpperInvariant();
        }
        public void StartRebind(ControlAction action, bool positiveMove, Action complete)
        {
            var input = actions[action];
            int index = action == ControlAction.Move ? (positiveMove ? 2 : 1) : choice == DeviceChoice.Keyboard ? 0 : 1;
            if (choice == DeviceChoice.Gamepad && action == ControlAction.Move) index = positiveMove ? 4 : 3;
            input.Disable();
            var op = input.PerformInteractiveRebinding(index)
                .WithControlsExcluding("<Mouse>")
                .WithControlsExcluding("<Pointer>")
                .WithControlsExcluding("<Touchscreen>")
                .WithCancelingThrough("<Keyboard>/escape")
                .OnComplete(x => FinishRebind(x, complete))
                .OnCancel(x => FinishRebind(x, complete));
            if (choice == DeviceChoice.Keyboard) op.WithControlsHavingToMatchPath("<Keyboard>");
            else op.WithControlsHavingToMatchPath("<Gamepad>");
            op.Start();
        }
        void FinishRebind(InputActionRebindingExtensions.RebindingOperation op, Action complete)
        {
            op.Dispose();
            actions[ControlAction.Move].actionMap.Enable();
            PlayerPrefs.SetString(PrefKey, map.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
            complete?.Invoke();
        }
        public void Dispose() { map.Disable(); map.Dispose(); }
    }

    public sealed class InputRouter : MonoBehaviour
    {
        static InputRouter active;
        void Awake() { active = this; }
        public PlayerControls[] players = new PlayerControls[2];
        public bool Rebinding { get; private set; }
        public PlayerControls Get(int slot) => players[slot];
        public void SetPlayer(int slot, DeviceChoice choice, Gamepad pad = null)
        {
            players[slot]?.Dispose();
            players[slot] = new PlayerControls(slot, choice, pad);
        }
        public void BeginRebind(int slot, ControlAction action, bool positiveMove, Action complete)
        {
            if (Rebinding) return;
            Rebinding = true;
            players[slot].StartRebind(action, positiveMove, () => { Rebinding = false; complete?.Invoke(); });
        }
        void Update()
        {
            if(Rebinding)return;
            for (int i = 0; i < players.Length; i++)
            {
                var player = players[i];
                player?.RefreshKeyboard();
                if (player == null || player.choice != DeviceChoice.Gamepad || player.gamepad != null) continue;
                foreach (var pad in Gamepad.all)
                {
                    bool used = false;
                    for (int j = 0; j < players.Length; j++) if (j != i && players[j] != null && players[j].gamepad == pad) used = true;
                    if (!used) { player.Reconnect(pad); break; }
                }
            }
        }
        void OnDestroy() { if (active == this) active = null; foreach (var player in players) player?.Dispose(); }
        static bool AnyPlayer(Func<PlayerControls, bool> check)
        {
            if (active == null) return false;
            foreach (var player in active.players) if (player != null && check(player)) return true;
            return false;
        }
        static bool KeyboardUnassigned()
        {
            if (active == null) return true;
            foreach (var player in active.players) if (player != null && player.choice == DeviceChoice.Keyboard) return false;
            return true;
        }
        static bool PadUnassigned(Gamepad pad)
        {
            if (active == null) return true;
            foreach (var player in active.players) if (player != null && player.gamepad == pad) return false;
            return true;
        }
        public static bool MenuUp()
        {
            if (AnyPlayer(p => p.Pressed(ControlAction.Jump))) return true;
            if (Keyboard.current != null && (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)) return true;
            foreach (var g in Gamepad.all) if (PadUnassigned(g) && (g.dpad.up.wasPressedThisFrame || g.leftStick.up.wasPressedThisFrame)) return true;
            return false;
        }
        public static bool MenuDown()
        {
            if (AnyPlayer(p => p.Pressed(ControlAction.Crouch))) return true;
            if (Keyboard.current != null && (Keyboard.current.downArrowKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame)) return true;
            foreach (var g in Gamepad.all) if (PadUnassigned(g) && (g.dpad.down.wasPressedThisFrame || g.leftStick.down.wasPressedThisFrame)) return true;
            return false;
        }
        public static bool MenuLeft()
        {
            if (AnyPlayer(p => p.Move < -.6f)) return true;
            if (Keyboard.current != null && (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame)) return true;
            foreach (var g in Gamepad.all) if (PadUnassigned(g) && (g.dpad.left.wasPressedThisFrame || g.leftStick.left.wasPressedThisFrame)) return true;
            return false;
        }
        public static bool MenuRight()
        {
            if (AnyPlayer(p => p.Move > .6f)) return true;
            if (Keyboard.current != null && (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame)) return true;
            foreach (var g in Gamepad.all) if (PadUnassigned(g) && (g.dpad.right.wasPressedThisFrame || g.leftStick.right.wasPressedThisFrame)) return true;
            return false;
        }
        public static bool MenuConfirm()
        {
            if (AnyPlayer(p => p.Pressed(ControlAction.Confirm))) return true;
            if (Keyboard.current != null && (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)) return true;
            foreach (var g in Gamepad.all) if (PadUnassigned(g) && g.buttonSouth.wasPressedThisFrame) return true;
            return false;
        }
        public static bool MenuBack()
        {
            if (AnyPlayer(p => p.Pressed(ControlAction.Back))) return true;
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) return true;
            foreach (var g in Gamepad.all) if (PadUnassigned(g) && g.buttonEast.wasPressedThisFrame) return true;
            return false;
        }

    }
}
