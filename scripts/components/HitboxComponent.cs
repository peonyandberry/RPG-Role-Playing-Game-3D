using Godot;
using System;

namespace RPG3D.Components
{
    /// <summary>
    /// Zon serangan (Area3D) yang mengesan sasaran di dalam julat pedang/tangan.
    /// Diaktifkan buat sementara waktu melalui ActivateForDuration() supaya tidak sentiasa aktif.
    /// </summary>
    public partial class HitboxComponent : Area3D
    {
        [ExportGroup("Attack Settings")]
        [Export] public float Damage { get; set; } = 10.0f;
        [Export] public float KnockbackForce { get; set; } = 5.0f;
        [Export] public Node3D OwnerBody { get; set; } // Badan pemilik (mengelakkan serangan sendiri)

        public override void _Ready()
        {
            // Matikan pengesanan secara lalai sehingga serangan diaktifkan
            Monitoring = false;
            Monitorable = false;
            SetVisualVisibility(false);
        }

        /// <summary>
        /// Mengaktifkan zon serangan buat sementara waktu (satu ayunan serangan).
        /// </summary>
        public async void ActivateForDuration(float duration = 0.2f)
        {
            Monitoring = true;
            Monitorable = true;
            SetVisualVisibility(true);

            await ToSignal(GetTree().CreateTimer(duration), SceneTreeTimer.SignalName.Timeout);

            // Berhenti jika nod telah dipadam semasa menunggu
            if (!IsInsideTree()) return;

            Monitoring = false;
            Monitorable = false;
            SetVisualVisibility(false);
        }

        private void SetVisualVisibility(bool visible)
        {
            foreach (var child in GetChildren())
            {
                if (child is MeshInstance3D mesh)
                {
                    mesh.Visible = visible;
                }
            }
        }
    }
}
