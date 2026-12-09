using Godot;
using RPG3D.Components;
using RPG3D.Resources;
using System;
using System.Collections.Generic;

namespace RPG3D.Autoloads
{
    /// <summary>
    /// Menjejak status pencarian (Quest) yang aktif dan telah selesai.
    /// Mendengar isyarat global (EnemyDefeated, ItemPickedUp) untuk mengemas kini kemajuan.
    /// </summary>
    public partial class QuestManager : Node
    {
        public static QuestManager Instance { get; private set; }

        /// <summary>
        /// Kelas pembantu untuk menyimpan kemajuan sesuatu quest pada runtime.
        /// </summary>
        public class QuestProgress
        {
            public QuestData Data { get; set; }
            public int CurrentAmount { get; set; }
            public bool IsCompleted { get; set; }
            public bool IsTurnedIn { get; set; }

            public QuestProgress(QuestData data)
            {
                Data = data;
                CurrentAmount = 0;
                IsCompleted = false;
                IsTurnedIn = false;
            }
        }

        // Quest yang sedang aktif (belum diserahkan)
        private readonly Dictionary<string, QuestProgress> _activeQuests = new Dictionary<string, QuestProgress>();
        // Quest yang telah diserahkan (tidak boleh diambil semula)
        private readonly HashSet<string> _completedQuests = new HashSet<string>();

        public IReadOnlyDictionary<string, QuestProgress> ActiveQuests => _activeQuests;

        /// <summary>
        /// Senarai ID quest yang telah diserahkan (untuk paparan Quest Log).
        /// </summary>
        public IReadOnlyCollection<string> GetCompletedQuestIds() => _completedQuests;

        public override void _EnterTree()
        {
            if (Instance != null && Instance != this)
            {
                QueueFree();
                return;
            }
            Instance = this;
        }

        public override void _Ready()
        {
            EventBus.Instance.EnemyDefeated += OnEnemyDefeated;
            EventBus.Instance.ItemPickedUp += OnItemPickedUp;
        }

        public override void _ExitTree()
        {
            if (EventBus.Instance != null)
            {
                EventBus.Instance.EnemyDefeated -= OnEnemyDefeated;
                EventBus.Instance.ItemPickedUp -= OnItemPickedUp;
            }
        }

        /// <summary>
        /// Menerima quest baharu (dipanggil oleh sistem dialog NPC).
        /// </summary>
        public bool AcceptQuest(QuestData quest)
        {
            if (quest == null || _activeQuests.ContainsKey(quest.QuestId) || _completedQuests.Contains(quest.QuestId))
                return false;

            _activeQuests[quest.QuestId] = new QuestProgress(quest);

            EventBus.Instance.EmitSignal(EventBus.SignalName.QuestAccepted, quest.QuestId);
            EventBus.Instance.EmitSignal(EventBus.SignalName.NotificationRequested, $"New Quest Accepted: {quest.Title}");
            return true;
        }

        /// <summary>
        /// Menambah kemajuan pada quest aktif yang sepadan (jenis objektif & ID sasaran).
        /// </summary>
        public void UpdateProgress(QuestData.QuestObjectiveType type, string targetId, int amount = 1)
        {
            foreach (var progress in _activeQuests.Values)
            {
                if (progress.IsCompleted) continue;
                if (progress.Data.ObjectiveType != type || progress.Data.TargetId != targetId) continue;

                progress.CurrentAmount = Mathf.Min(progress.CurrentAmount + amount, progress.Data.TargetAmount);

                EventBus.Instance.EmitSignal(
                    EventBus.SignalName.QuestProgressUpdated,
                    progress.Data.QuestId,
                    progress.CurrentAmount,
                    progress.Data.TargetAmount);

                if (progress.CurrentAmount >= progress.Data.TargetAmount)
                {
                    progress.IsCompleted = true;
                    EventBus.Instance.EmitSignal(EventBus.SignalName.NotificationRequested, $"Quest Objective Complete: {progress.Data.Title}");
                }
            }
        }

        /// <summary>
        /// Menyerahkan quest yang telah selesai dan memberikan ganjaran (EXP / Item).
        /// Dipanggil oleh sistem dialog NPC semasa pemain menyerahkan misi.
        /// </summary>
        public bool CompleteAndClaimReward(string questId, HealthStatsComponent playerStats, InventoryComponent playerInventory)
        {
            if (!_activeQuests.TryGetValue(questId, out QuestProgress progress))
                return false;

            if (!progress.IsCompleted || progress.IsTurnedIn)
                return false;

            QuestData quest = progress.Data;

            if (playerStats != null && quest.ExpReward > 0)
            {
                playerStats.AddExp(quest.ExpReward);
            }

            if (playerInventory != null && quest.ItemReward != null && quest.ItemRewardQuantity > 0)
            {
                playerInventory.AddItem(quest.ItemReward, quest.ItemRewardQuantity);
            }

            progress.IsTurnedIn = true;
            _activeQuests.Remove(questId);
            _completedQuests.Add(questId);

            EventBus.Instance.EmitSignal(EventBus.SignalName.QuestCompleted, quest.QuestId);
            EventBus.Instance.EmitSignal(EventBus.SignalName.NotificationRequested, $"Quest Completed: {quest.Title} (+{quest.ExpReward} EXP)");
            return true;
        }

        private void OnEnemyDefeated(string enemyId, int expReward)
        {
            UpdateProgress(QuestData.QuestObjectiveType.DefeatEnemies, enemyId, 1);
        }

        private void OnItemPickedUp(string itemId, int quantity)
        {
            UpdateProgress(QuestData.QuestObjectiveType.CollectItems, itemId, quantity);
        }
    }
}
