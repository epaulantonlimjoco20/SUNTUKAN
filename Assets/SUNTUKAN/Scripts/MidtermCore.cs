using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Suntukan
{
    public enum MidtermScreen { Title, Heroes, Select, Controls, Options, Fight, Results }
    public enum MidtermFighterState { Idle, Walk, PunchStartup, PunchActive, PunchRecovery, Hurt, Dizzy, Falling, Victory }

    public sealed class MidtermHero
    {
        public readonly string Id, Name, Subtitle, PortraitFile, Description;
        public readonly Texture2D Portrait;
        public readonly Texture2D Avatar;
        public readonly Texture2D[][] Frames = new Texture2D[6][];
        public readonly Texture2D[][] MirroredFrames = new Texture2D[6][];
        static Texture2D LoadArtwork(string path)
        {
            var sprite = Resources.Load<Sprite>(path);
            return sprite != null ? sprite.texture : Resources.Load<Texture2D>(path);
        }
        public MidtermHero(string id, string name, string subtitle, string portrait, string description)
        {
            Id = id; Name = name; Subtitle = subtitle; PortraitFile = portrait; Description = description;
            Portrait = LoadArtwork("Midterm/Portraits/" + portrait);
            Avatar = LoadArtwork("Midterm/Avatars/" + id);
            string[] states = { "Idle", "Walk", "Punch", "Hurt", "Fall", "Victory" };
            for (int s = 0; s < states.Length; s++)
            {
                Frames[s] = new Texture2D[4];
                MirroredFrames[s] = new Texture2D[4];
                for (int i = 0; i < 4; i++)
                {
                    Frames[s][i] = LoadArtwork("Midterm/Frames/" + id + "/" + states[s] + "/" + i.ToString("00"));
                    MirroredFrames[s][i] = LoadArtwork("Midterm/Frames/" + id + "/Mirror/" + states[s] + "/" + i.ToString("00"));
                    if (Frames[s][i] == null) Debug.LogError("Nawawalang larawan: " + id + " " + states[s] + " " + i);
                    else Frames[s][i].filterMode = FilterMode.Point;
                    if (MirroredFrames[s][i] == null) Debug.LogError("Nawawalang nakaharap na larawan: " + id + " " + states[s] + " " + i);
                    else MirroredFrames[s][i].filterMode = FilterMode.Point;
                }
            }
        }
    }

    public static class MidtermHeroCatalog
    {
        public static MidtermHero[] Create() => new[]
        {
            new MidtermHero("JoseRizal", "JOSÉ RIZAL", "ANG APO NG KAMALAYAN", "01_Jose_Rizal", "Manunulat at manggagamot na nagmulat sa bayan sa pamamagitan ng kaniyang mga akda."),
            new MidtermHero("GabrielaSilang", "GABRIELA SILANG", "ANG MANDIRIGMA NG ILOKOS", "02_Gabriela_Silang", "Pinamunuan ang paglaban sa Ilocos nang may tapang at paninindigan."),
            new MidtermHero("AndresBonifacio", "ANDRÉS BONIFACIO", "ANG SUPREMO NG KATIPUNAN", "03_Andres_Bonifacio", "Isa sa mga nagtatag ng Katipunan at nanguna sa paghihimagsik."),
            new MidtermHero("Lapulapu", "LAPULAPU", "ANG TAGAPAGTANGGOL NG MACTAN", "04_Lapulapu", "Pinunong nakilala sa pagtatanggol sa Mactan laban sa mananakop."),
            new MidtermHero("TandangSora", "TANDANG SORA", "ANG INA NG HIMAGSIKAN", "05_Tandang_Sora", "Nagbigay ng kanlungan at pag-aaruga sa mga lumaban para sa bayan."),
            new MidtermHero("AntonioLuna", "ANTONIO LUNA", "ANG HENERAL ARTIKULO UNO", "06_Antonio_Luna", "Heneral na nakilala sa mahigpit na disiplina at pagtatanggol sa kalayaan."),
            new MidtermHero("GregorioDelPilar", "GREGORIO DEL PILAR", "ANG BATANG HENERAL", "07_Gregorio_del_Pilar", "Batang heneral na lumaban nang buong tapang sa pagtatanggol sa bansa."),
            new MidtermHero("EmilioAguinaldo", "EMILIO AGUINALDO", "ANG UNANG PANGULO", "08_Emilio_Aguinaldo", "Namuno sa himagsikan at naging unang pangulo ng Pilipinas."),
        };
    }

    public sealed class MidtermStreak
    {
        public int Count { get; private set; }
        public bool Resolve(bool hit)
        {
            Count = hit ? Count + 1 : 0;
            if (Count != 5) return false;
            Count = 0;
            return true;
        }
        public void Reset() { Count = 0; }
    }

    public sealed class MidtermPlayerInput
    {
        public readonly int Slot;
        public int GamepadId = -1;
        public bool UsingGamepad;
        public MidtermPlayerInput(int slot) { Slot = slot; }
        public Gamepad Pad
        {
            get { foreach (var pad in Gamepad.all) if (pad.deviceId == GamepadId) return pad; return null; }
        }
        public float Move
        {
            get
            {
                var k = Keyboard.current;
                float keys = k == null ? 0 : Slot == 0 ?
                    (k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f) :
                    (k.rightArrowKey.isPressed ? 1f : 0f) - (k.leftArrowKey.isPressed ? 1f : 0f);
                var pad = Pad;
                float gamepad = pad == null ? 0 : Mathf.Abs(pad.dpad.x.ReadValue()) > .5f ? pad.dpad.x.ReadValue() : pad.leftStick.x.ReadValue();
                if (Mathf.Abs(gamepad) < .24f) gamepad = 0;
                if (keys != 0) UsingGamepad = false;
                else if (gamepad != 0) UsingGamepad = true;
                return UsingGamepad && gamepad != 0 ? gamepad : keys;
            }
        }
        public bool Punch
        {
            get
            {
                var k = Keyboard.current; var p = Pad;
                bool key = k != null && (Slot == 0 ? k.fKey.wasPressedThisFrame : k.rightShiftKey.wasPressedThisFrame);
                bool button = p != null && p.buttonSouth.wasPressedThisFrame;
                if (key) UsingGamepad = false;
                if (button) UsingGamepad = true;
                return key || button;
            }
        }
        public bool Back
        {
            get
            {
                var k = Keyboard.current; var p = Pad;
                return (k != null && (Slot == 0 ? k.gKey.wasPressedThisFrame : k.rightCtrlKey.wasPressedThisFrame)) ||
                       (p != null && p.buttonEast.wasPressedThisFrame);
            }
        }
    }

    public sealed class MidtermInputRouter
    {
        public readonly MidtermPlayerInput[] Players = { new MidtermPlayerInput(0), new MidtermPlayerInput(1) };
        readonly bool[] awaitingReconnect = new bool[2];
        public void UpdatePairing()
        {
            foreach (var player in Players)
                if (player.GamepadId >= 0 && player.Pad == null)
                {
                    awaitingReconnect[player.Slot] = true;
                    player.GamepadId = -1;
                    player.UsingGamepad = false;
                }
            // Each controller has one owner. The first controller defaults to
            // P2, preserving two-keyboard play; two controllers map P1/P2.
            if (!awaitingReconnect[0] && !awaitingReconnect[1] && Gamepad.all.Count >= 2 && Players[0].GamepadId < 0 && Players[1].GamepadId < 0)
            { Players[0].GamepadId = Gamepad.all[0].deviceId; Players[1].GamepadId = Gamepad.all[1].deviceId; }
            else foreach (var pad in Gamepad.all)
            {
                if (pad.leftShoulder.wasPressedThisFrame) Claim(pad.deviceId, 0);
                else if (pad.rightShoulder.wasPressedThisFrame) Claim(pad.deviceId, 1);
                else if (Players[0].GamepadId != pad.deviceId && Players[1].GamepadId != pad.deviceId)
                {
                    int reconnectSlot = awaitingReconnect[0] && Players[0].GamepadId < 0 ? 0 :
                        awaitingReconnect[1] && Players[1].GamepadId < 0 ? 1 : -1;
                    if (reconnectSlot >= 0)
                    { Players[reconnectSlot].GamepadId = pad.deviceId; awaitingReconnect[reconnectSlot] = false; }
                    else if (Players[1].GamepadId < 0) Players[1].GamepadId = pad.deviceId;
                    else if (Players[0].GamepadId < 0) Players[0].GamepadId = pad.deviceId;
                }
            }
        }
        public void Claim(int id, int slot)
        {
            Players[1 - slot].GamepadId = Players[1 - slot].GamepadId == id ? -1 : Players[1 - slot].GamepadId;
            Players[slot].GamepadId = id;
            Players[slot].UsingGamepad = true;
            awaitingReconnect[slot] = false;
        }
    }
}
