using Godot;
using RPG3D.Autoloads;
using RPG3D.Resources;
using System;
using System.Collections.Generic;

namespace RPG3D.Components
{
    /// <summary>
    /// Mewakili satu slot di dalam beg inventori pemain.
    /// </summary>
    public class InventorySlot
    {
        public ItemData Item { get; set; }
        public int Quantity { get; set; }

        public InventorySlot(ItemData item, int quantity)
        {
            Item = item;
            Quantity = quantity;
        }
    }

    /// <summary>
    /// Komponen pengurusan inventori pemain: menyimpan, menambah, membuang, dan menggunakan item.
    /// </summary>
    public partial class InventoryComponent : Node
    {
        [Export] public int MaxSlots { get; set; } = 20;
        [Export] public HealthStatsComponent OwnerStats { get; set; }

        public List<InventorySlot> Slots { get; private set; } = new List<InventorySlot>();

        /// <summary>
        /// Menambah item ke dalam inventori. Mengembalikan true jika berjaya.
        /// </summary>
        public bool AddItem(ItemData item, int quantity = 1)
        {
            if (item == null || quantity <= 0) return false;

            // 1. Jika item boleh bertindan (Stackable), cari slot sedia ada yang belum penuh
            if (item.IsStackable)
            {
                foreach (var slot in Slots)
                {
                    if (slot.Item.ItemId == item.ItemId && slot.Quantity < item.MaxStackSize)
                    {
                        int spaceLeft = item.MaxStackSize - slot.Quantity;
                        int amountToAdd = Mathf.Min(quantity, spaceLeft);
                        slot.Quantity += amountToAdd;
                        quantity -= amountToAdd;

                        if (quantity <= 0)
                        {
                            NotifyInventoryChanged(item.ItemId, amountToAdd);
                            return true;
                        }
                    }
                }
            }

            // 2. Masukkan baki item ke dalam slot baharu jika masih ada ruang
            while (quantity > 0)
            {
                if (Slots.Count >= MaxSlots)
                {
                    EventBus.Instance?.EmitSignal(EventBus.SignalName.NotificationRequested, "Inventory is full!");
                    EventBus.Instance?.EmitSignal(EventBus.SignalName.InventoryUpdated);
                    return false;
                }

                int amountForNewSlot = item.IsStackable ? Mathf.Min(quantity, item.MaxStackSize) : 1;
                Slots.Add(new InventorySlot(item, amountForNewSlot));
                quantity -= amountForNewSlot;
            }

            NotifyInventoryChanged(item.ItemId, 1);
            return true;
        }

        /// <summary>
        /// Membuang sejumlah item berdasarkan ItemId (contoh: apabila menyerahkan item Quest).
        /// </summary>
        public bool RemoveItem(string itemId, int quantity = 1)
        {
            if (GetItemCount(itemId) < quantity) return false;

            for (int i = Slots.Count - 1; i >= 0; i--)
            {
                if (Slots[i].Item.ItemId == itemId)
                {
                    if (Slots[i].Quantity <= quantity)
                    {
                        quantity -= Slots[i].Quantity;
                        Slots.RemoveAt(i);
                    }
                    else
                    {
                        Slots[i].Quantity -= quantity;
                        quantity = 0;
                    }

                    if (quantity <= 0) break;
                }
            }

            EventBus.Instance?.EmitSignal(EventBus.SignalName.InventoryUpdated);
            return true;
        }

        /// <summary>
        /// Menggunakan item pada indeks slot tertentu (contoh: meminum Posyen).
        /// </summary>
        public void UseItemAtSlot(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= Slots.Count) return;

            InventorySlot slot = Slots[slotIndex];
            if (slot.Item.Type == ItemData.ItemType.Consumable)
            {
                if (OwnerStats != null)
                {
                    OwnerStats.Heal(slot.Item.EffectValue);
                    AudioManager.Instance?.PlayHeal();
                    EventBus.Instance?.EmitSignal(EventBus.SignalName.NotificationRequested, $"Used {slot.Item.ItemName} (+{slot.Item.EffectValue} HP)");
                }

                slot.Quantity--;
                if (slot.Quantity <= 0)
                {
                    Slots.RemoveAt(slotIndex);
                }

                EventBus.Instance?.EmitSignal(EventBus.SignalName.InventoryUpdated);
            }
        }

        /// <summary>
        /// Mengira jumlah keseluruhan item tertentu di dalam beg.
        /// </summary>
        public int GetItemCount(string itemId)
        {
            int total = 0;
            foreach (var slot in Slots)
            {
                if (slot.Item.ItemId == itemId)
                {
                    total += slot.Quantity;
                }
            }
            return total;
        }

        private void NotifyInventoryChanged(string itemId, int quantity)
        {
            EventBus.Instance?.EmitSignal(EventBus.SignalName.ItemPickedUp, itemId, quantity);
            EventBus.Instance?.EmitSignal(EventBus.SignalName.InventoryUpdated);
        }
    }
}
