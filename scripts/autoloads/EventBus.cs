using Godot;
using System;

namespace RPG3D.Autoloads
{
    /// <summary>
    /// EventBus (Signal Bus) bertindak sebagai hab komunikasi pusat antara semua sistem RPG
    /// (Combat, Inventory, Quest, UI) tanpa perlu merujuk nod secara langsung (Loose Coupling).
    /// </summary>
    public partial class EventBus : Node
    {
        // Singleton instance untuk akses mudah dari mana-mana skrip C#
        public static EventBus Instance { get; private set; }

        // --- ISYARAT PEMAIN & STATS (PLAYER & STATS SIGNALS) ---
        [Signal]
        public delegate void PlayerHealthChangedEventHandler(float currentHealth, float maxHealth);

        [Signal]
        public delegate void PlayerExpGainedEventHandler(int amount, int currentExp, int nextLevelExp);

        [Signal]
        public delegate void PlayerLeveledUpEventHandler(int newLevel);

        [Signal]
        public delegate void PlayerDiedEventHandler();

        // --- ISYARAT PERTARUNGAN (COMBAT SIGNALS) ---
        [Signal]
        public delegate void EnemyDefeatedEventHandler(string enemyId, int expReward);

        // --- ISYARAT INVENTORI (INVENTORY SIGNALS) ---
        [Signal]
        public delegate void InventoryUpdatedEventHandler();

        [Signal]
        public delegate void ItemPickedUpEventHandler(string itemId, int quantity);

        // --- ISYARAT DIALOG & QUEST (DIALOGUE & QUEST SIGNALS) ---
        [Signal]
        public delegate void DialogueStartedEventHandler(string npcName);

        [Signal]
        public delegate void DialogueLineUpdatedEventHandler(string speakerName, string lineText, int currentIndex, int totalLines);

        [Signal]
        public delegate void DialogueEndedEventHandler();

        [Signal]
        public delegate void QuestAcceptedEventHandler(string questId);

        [Signal]
        public delegate void QuestProgressUpdatedEventHandler(string questId, int currentAmount, int targetAmount);

        [Signal]
        public delegate void QuestCompletedEventHandler(string questId);

        // --- ISYARAT UI & NOTIFIKASI ---
        [Signal]
        public delegate void NotificationRequestedEventHandler(string message);

        public override void _EnterTree()
        {
            if (Instance != null && Instance != this)
            {
                QueueFree();
                return;
            }
            Instance = this;
        }
    }
}
