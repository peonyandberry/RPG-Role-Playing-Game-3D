using Godot;
using RPG3D.Autoloads;
using System;

namespace RPG3D.Player
{
    /// <summary>
    /// Mengawal putaran kamera orang ketiga (Third-Person) menggunakan tetikus
    /// dan mengehadkan sudut dongakan (Pitch) supaya kamera tidak menembusi lantai.
    /// </summary>
    public partial class CameraRig : Node3D
    {
        [ExportGroup("Camera Settings")]
        [Export] public float MouseSensitivity { get; set; } = 0.003f;
        [Export] public float MinPitchDegrees { get; set; } = -60.0f;
        [Export] public float MaxPitchDegrees { get; set; } = 45.0f;

        private SpringArm3D _springArm;

        public override void _Ready()
        {
            _springArm = GetNode<SpringArm3D>("SpringArm3D");

            // Pastikan kamera tidak bertembung dengan badan pemain sendiri
            if (GetParent() is PhysicsBody3D parentBody)
            {
                _springArm.AddExcludedObject(parentBody.GetRid());
            }
        }

        public override void _UnhandledInput(InputEvent @event)
        {
            // Hanya gerakkan kamera jika permainan berada dalam mod 'Playing'
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
                return;

            if (@event is InputEventMouseMotion mouseMotion)
            {
                // Putar CameraRig secara mendatar (Yaw - Paksi Y)
                RotateY(-mouseMotion.Relative.X * MouseSensitivity);

                // Putar SpringArm3D secara menegak (Pitch - Paksi X)
                float currentPitch = _springArm.Rotation.X;
                float newPitch = currentPitch - (mouseMotion.Relative.Y * MouseSensitivity);

                // Hadkan sudut dongakan dalam radian
                newPitch = Mathf.Clamp(newPitch, Mathf.DegToRad(MinPitchDegrees), Mathf.DegToRad(MaxPitchDegrees));
                _springArm.Rotation = new Vector3(newPitch, _springArm.Rotation.Y, _springArm.Rotation.Z);
            }
        }
    }
}
