using UnityEngine;
using UnityEngine.InputSystem;

namespace Sunny.Input
{
    /// <summary>Keyboard + gamepad bindings, built in code so they never depend on a generated class.</summary>
    public static class GameInput
    {
        static InputActionMap map;
        static InputAction move, jump, dash, pause, submit, back;

        static void Ensure()
        {
            if (map != null) return;
            map = new InputActionMap("Game");
            move = map.AddAction("Move", InputActionType.Value);
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
            move.AddBinding("<Gamepad>/leftStick");
            move.AddBinding("<Gamepad>/dpad");

            jump = map.AddAction("Jump", InputActionType.Button);
            jump.AddBinding("<Keyboard>/space");
            jump.AddBinding("<Keyboard>/z");
            jump.AddBinding("<Keyboard>/k");
            jump.AddBinding("<Gamepad>/buttonSouth");

            dash = map.AddAction("Dash", InputActionType.Button);
            dash.AddBinding("<Keyboard>/leftShift");
            dash.AddBinding("<Keyboard>/x");
            dash.AddBinding("<Keyboard>/j");
            dash.AddBinding("<Gamepad>/buttonWest");
            dash.AddBinding("<Gamepad>/rightTrigger");

            pause = map.AddAction("Pause", InputActionType.Button);
            pause.AddBinding("<Keyboard>/escape");
            pause.AddBinding("<Keyboard>/p");
            pause.AddBinding("<Gamepad>/start");

            submit = map.AddAction("Submit", InputActionType.Button);
            submit.AddBinding("<Keyboard>/enter");
            submit.AddBinding("<Keyboard>/space");
            submit.AddBinding("<Gamepad>/buttonSouth");

            back = map.AddAction("Back", InputActionType.Button);
            back.AddBinding("<Keyboard>/escape");
            back.AddBinding("<Gamepad>/buttonEast");

            map.Enable();
        }

        // ---- Simulated input (automated tests, demos). When Simulated is true, devices are ignored.
        public static bool Simulated;
        public static Vector2 SimMove;
        public static bool SimJumpHeld;
        static bool simJump, simDash, simPause, simSubmit, simBack;

        /// <summary>Domain reload is off in this project, so statics must be reset when Play starts.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetStatics()
        {
            Simulated = false;
            SimMove = Vector2.zero;
            SimJumpHeld = false;
            simJump = simDash = simPause = simSubmit = simBack = false;
        }

        /// <summary>Press a button once in simulated mode: "jump", "dash", "pause", "submit" or "back".</summary>
        public static void SimPress(string button)
        {
            switch (button)
            {
                case "jump": simJump = true; break;
                case "dash": simDash = true; break;
                case "pause": simPause = true; break;
                case "submit": simSubmit = true; break;
                case "back": simBack = true; break;
            }
        }

        static bool Take(ref bool flag)
        {
            bool v = flag;
            flag = false;
            return v;
        }

        public static Vector2 Move { get { if (Simulated) return SimMove; Ensure(); var v = move.ReadValue<Vector2>(); return new Vector2(Dead(v.x), Dead(v.y)); } }
        public static bool JumpPressed { get { if (Simulated) return Take(ref simJump); Ensure(); return jump.WasPressedThisFrame(); } }
        public static bool JumpHeld { get { if (Simulated) return SimJumpHeld; Ensure(); return jump.IsPressed(); } }
        public static bool DashPressed { get { if (Simulated) return Take(ref simDash); Ensure(); return dash.WasPressedThisFrame(); } }
        public static bool PausePressed { get { if (Simulated) return Take(ref simPause); Ensure(); return pause.WasPressedThisFrame(); } }
        public static bool SubmitPressed { get { if (Simulated) return Take(ref simSubmit); Ensure(); return submit.WasPressedThisFrame(); } }
        public static bool BackPressed { get { if (Simulated) return Take(ref simBack); Ensure(); return back.WasPressedThisFrame(); } }
        public static bool AnyPressed { get { if (Simulated) return SubmitPressed || JumpPressed; Ensure(); return SubmitPressed || JumpPressed || DashPressed || (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame); } }

        static float Dead(float v) => Mathf.Abs(v) < 0.35f ? 0f : Mathf.Sign(v) * Mathf.InverseLerp(0.35f, 1f, Mathf.Abs(v));
    }
}
