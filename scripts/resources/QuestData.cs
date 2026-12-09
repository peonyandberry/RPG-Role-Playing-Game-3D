using Godot;
using System;

namespace RPG3D.Resources
{
    /// <summary>
    /// Custom Resource untuk mendefinisikan struktur pencarian (Quest) dan ganjarannya.
    /// </summary>
    [GlobalClass]
    public partial class QuestData : Resource
    {
        public enum QuestObjectiveType
        {
            DefeatEnemies,  // Kalahkan sejumlah musuh tertentu
            CollectItems,   // Kumpul sejumlah item tertentu
            TalkToNpc       // Bercakap dengan NPC tertentu
        }

        [ExportGroup("Quest Details")]
        [Export] public string QuestId { get; set; } = "quest_001";
        [Export] public string Title { get; set; } = "Slime Threat in the Valley";
        [Export(PropertyHint.MultilineText)] public string Description { get; set; } = "Defeat 3 enemies in the test arena.";

        [ExportGroup("Objective")]
        [Export] public QuestObjectiveType ObjectiveType { get; set; } = QuestObjectiveType.DefeatEnemies;
        [Export] public string TargetId { get; set; } = "enemy_slime"; // ID musuh, item, atau NPC sasaran
        [Export] public int TargetAmount { get; set; } = 3;

        [ExportGroup("Rewards")]
        [Export] public int ExpReward { get; set; } = 150;
        [Export] public ItemData ItemReward { get; set; }
        [Export] public int ItemRewardQuantity { get; set; } = 1;
    }
}
