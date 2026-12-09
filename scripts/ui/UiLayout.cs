using Godot;
using System;

namespace RPG3D.UI
{
    /// <summary>
    /// Helper susun atur UI: menetapkan anchor FullRect secara eksplisit (parent-independent)
    /// supaya boleh dipanggil sebelum AddChild() tanpa menghasilkan layout terpotong.
    /// </summary>
    public static class UiLayout
    {
        public static void MakeFullRect(Control control)
        {
            control.AnchorLeft = 0;
            control.AnchorTop = 0;
            control.AnchorRight = 1;
            control.AnchorBottom = 1;
            control.OffsetLeft = 0;
            control.OffsetTop = 0;
            control.OffsetRight = 0;
            control.OffsetBottom = 0;
            control.GrowHorizontal = Control.GrowDirection.Both;
            control.GrowVertical = Control.GrowDirection.Both;
        }
    }
}
