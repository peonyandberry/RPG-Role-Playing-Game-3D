using Godot;
using RPG3D.Autoloads;
using RPG3D.UI;
using System;

namespace RPG3D.Components
{
    /// <summary>
    /// Zon kerosakan (Area3D) yang menerima serangan daripada HitboxComponent.
    /// Menguruskan kerosakan, isyarat HitReceived, dan tempoh kebal (invulnerability) seketika.
    /// </summary>
    public partial class HurtboxComponent : Area3D
    {
        [Signal]
        public delegate void HitReceivedEventHandler(float damage, Vector3 knockbackDirection, float knockbackForce);

        [ExportGroup("Damage Settings")]
        [Export] public HealthStatsComponent HealthStats { get; set; }
        [Export] public Node3D OwnerBody { get; set; }
        [Export] public float InvulnerabilityDuration { get; set; } = 0.4f;

        private bool _isInvulnerable = false;

        public override void _Ready()
        {
            AreaEntered += OnAreaEntered;
        }

        private void OnAreaEntered(Area3D area)
        {
            if (area is not HitboxComponent hitbox) return;
            if (_isInvulnerable) return;

            // Abaikan serangan daripada badan sendiri (hitbox pemilik yang sama)
            if (hitbox.OwnerBody != null && hitbox.OwnerBody == OwnerBody) return;

            HealthStats?.TakeDamage(hitbox.Damage);

            // Mainkan SFX timpakan dan spawn nombor kerosakan terapung 3D
            AudioManager.Instance?.PlayHitImpact();

            var damageNumber = new FloatingDamageNumber();
            damageNumber.Initialize(hitbox.Damage, isCriticalOrPlayerHit: true);
            GetTree().CurrentScene.AddChild(damageNumber);
            damageNumber.GlobalPosition = GlobalPosition + new Vector3(0, 0.7f, 0);

            // Arah knockback: daripada penyerang kepada penerima
            Vector3 direction = Vector3.Zero;
            if (hitbox.OwnerBody != null && OwnerBody != null)
            {
                direction = (OwnerBody.GlobalPosition - hitbox.OwnerBody.GlobalPosition).Normalized();
                direction.Y = 0;
            }

            EmitSignal(SignalName.HitReceived, hitbox.Damage, direction, hitbox.KnockbackForce);

            // Aktifkan tempoh kebal seketika supaya tidak menerima spam kerosakan
            _isInvulnerable = true;
            StartInvulnerabilityTimer();
        }

        private async void StartInvulnerabilityTimer()
        {
            await ToSignal(GetTree().CreateTimer(InvulnerabilityDuration), SceneTreeTimer.SignalName.Timeout);
            if (IsInsideTree())
            {
                _isInvulnerable = false;
            }
        }
    }
}
