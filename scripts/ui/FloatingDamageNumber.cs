using Godot;
using System;

namespace RPG3D.UI
{
    /// <summary>
    /// Nombor kerosakan 3D terapung (contoh: "-15") yang muncul di lokasi hit,
    /// bergerak ke atas sambil pudar, kemudian memadamkan dirinya sendiri.
    /// </summary>
    public partial class FloatingDamageNumber : Label3D
    {
        public void Initialize(float damageAmount, bool isCriticalOrPlayerHit = false)
        {
            Text = $"-{Mathf.RoundToInt(damageAmount)}";
            Modulate = isCriticalOrPlayerHit
                ? new Color(1.0f, 0.25f, 0.25f, 1.0f)   // merah terang (kerosakan diterima)
                : new Color(1.0f, 0.85f, 0.20f, 1.0f);  // kuning cerah (kerosakan diberikan)

            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled;
            NoDepthTest = true;
            FontSize = 48;
            OutlineSize = 8;
            OutlineModulate = new Color(0.05f, 0.05f, 0.08f, 1.0f);

            Animate();
        }

        private void Animate()
        {
            Vector3 startPos = Position;
            Tween tween = CreateTween();
            tween.TweenProperty(this, "position", startPos + new Vector3(0, 1.2f, 0), 0.8f)
                .SetEase(Tween.EaseType.Out);
            tween.Parallel().TweenProperty(this, "modulate:a", 0.0f, 0.8f).SetDelay(0.2f);
            tween.TweenCallback(Callable.From(QueueFree));
        }
    }
}
