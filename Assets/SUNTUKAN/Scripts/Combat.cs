using System;
using UnityEngine;

namespace Suntukan
{
    public struct FighterCommand
    {
        public float move;
        public bool jump, crouch, block, light, heavy, kick, grab, special, ultimate, tag, assist, dash, taunt;
        public static FighterCommand From(PlayerControls controls)
        {
            if (controls == null) return default;
            return new FighterCommand
            {
                move = controls.Move, jump = controls.Pressed(ControlAction.Jump),
                crouch = controls.Held(ControlAction.Crouch), block = controls.Held(ControlAction.Block),
                light = controls.Pressed(ControlAction.Light), heavy = controls.Pressed(ControlAction.Heavy),
                kick = controls.Pressed(ControlAction.Kick), grab = controls.Pressed(ControlAction.Grab),
                special = controls.Pressed(ControlAction.Special), ultimate = controls.Pressed(ControlAction.Ultimate),
                tag = controls.Pressed(ControlAction.Tag), assist = controls.Pressed(ControlAction.Assist),
                dash = controls.Pressed(ControlAction.Dash),
                taunt = controls.Pressed(ControlAction.Taunt)
            };
        }
    }




}
