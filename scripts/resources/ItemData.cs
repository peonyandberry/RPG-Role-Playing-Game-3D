using Godot;
using System;

namespace RPG3D.Resources
{
    /// <summary>
    /// Custom Resource untuk mendefinisikan setiap jenis item dalam permainan
    /// (Senjata, Posyen, Bahan, atau Item Misi).
    /// </summary>
    [GlobalClass]
    public partial class ItemData : Resource
    {
        public enum ItemType
        {
            Consumable, // Posyen / Makanan (memulihkan HP)
            Weapon,     // Pedang / Peralatan serangan
            Armor,      // Perisai / Pertahanan
            QuestItem,  // Item khas untuk misi
            Misc        // Barang jualan / bahan
        }

        [ExportGroup("General Info")]
        [Export] public string ItemId { get; set; } = "item_001";
        [Export] public string ItemName { get; set; } = "Health Potion";
        [Export(PropertyHint.MultilineText)] public string Description { get; set; } = "Memulihkan 30 HP.";
        [Export] public Texture2D Icon { get; set; }
        [Export] public ItemType Type { get; set; } = ItemType.Consumable;

        [ExportGroup("Inventory & Stats")]
        [Export] public bool IsStackable { get; set; } = true;
        [Export] public int MaxStackSize { get; set; } = 99;
        [Export] public float EffectValue { get; set; } = 30.0f; // Jumlah HP dipulih atau bonus Attack/Defense
        [Export] public int GoldValue { get; set; } = 10;
    }
}
