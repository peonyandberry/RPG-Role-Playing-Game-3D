using Godot;
using System;

namespace RPG3D.Resources
{
    /// <summary>
    /// Custom Resource untuk menyimpan konfigurasi statistik asas bagi Pemain atau Musuh.
    /// Boleh disimpan sebagai fail .tres di dalam folder data/.
    /// </summary>
    [GlobalClass]
    public partial class StatsData : Resource
    {
        [ExportGroup("Base Attributes")]
        [Export] public string CharacterName { get; set; } = "Hero";
        [Export] public int StartingLevel { get; set; } = 1;
        [Export] public float BaseMaxHealth { get; set; } = 100.0f;
        [Export] public float BaseAttack { get; set; } = 15.0f;
        [Export] public float BaseDefense { get; set; } = 5.0f;

        [ExportGroup("Leveling Scaling")]
        [Export] public int BaseExpToNextLevel { get; set; } = 100;
        [Export] public float ExpGrowthMultiplier { get; set; } = 1.5f;
        [Export] public float HealthPerLevel { get; set; } = 20.0f;
        [Export] public float AttackPerLevel { get; set; } = 4.0f;
        [Export] public float DefensePerLevel { get; set; } = 2.0f;
    }
}
