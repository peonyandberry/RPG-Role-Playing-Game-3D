using Godot;
using RPG3D.Autoloads;
using RPG3D.Resources;
using System;

namespace RPG3D.Components
{
    /// <summary>
    /// Komponen modular untuk menguruskan HP, Kerosakan (Damage), EXP, dan Naik Tahap (Level Up).
    /// Boleh dipasang pada Pemain (IsPlayer = true) mahupun Musuh (IsPlayer = false).
    /// </summary>
    public partial class HealthStatsComponent : Node
    {
        [Export] public StatsData BaseStats { get; set; }
        [Export] public bool IsPlayer { get; set; } = false;

        // Status semasa (Runtime)
        public int CurrentLevel { get; private set; }
        public float MaxHealth { get; private set; }
        public float CurrentHealth { get; private set; }
        public float CurrentAttack { get; private set; }
        public float CurrentDefense { get; private set; }

        public int CurrentExp { get; private set; }
        public int ExpToNextLevel { get; private set; }
        public bool IsDead { get; private set; } = false;

        // Isyarat tempatan (berguna untuk musuh individu)
        [Signal] public delegate void HealthChangedEventHandler(float currentHp, float maxHp);
        [Signal] public delegate void DiedEventHandler();

        public override void _Ready()
        {
            InitializeStats();
        }

        public void InitializeStats()
        {
            if (BaseStats == null)
            {
                // Nilai lalai jika StatsData belum ditetapkan di Inspector
                BaseStats = new StatsData();
            }

            CurrentLevel = BaseStats.StartingLevel;
            MaxHealth = BaseStats.BaseMaxHealth;
            CurrentHealth = MaxHealth;
            CurrentAttack = BaseStats.BaseAttack;
            CurrentDefense = BaseStats.BaseDefense;
            CurrentExp = 0;
            ExpToNextLevel = BaseStats.BaseExpToNextLevel;
            IsDead = false;

            EmitHealthSignals();
        }

        /// <summary>
        /// Menerima serangan dan menolak HP selepas mengambil kira nilai Defense.
        /// </summary>
        public void TakeDamage(float rawDamage)
        {
            if (IsDead) return;

            // Formula pengurangan kerosakan asas (minimum 1 damage)
            float mitigatedDamage = Mathf.Max(1.0f, rawDamage - (CurrentDefense * 0.5f));
            CurrentHealth = Mathf.Clamp(CurrentHealth - mitigatedDamage, 0.0f, MaxHealth);

            EmitHealthSignals();

            if (CurrentHealth <= 0.0f)
            {
                Die();
            }
        }

        /// <summary>
        /// Memulihkan HP (contoh: selepas menggunakan Posyen).
        /// </summary>
        public void Heal(float amount)
        {
            if (IsDead || amount <= 0) return;

            CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0.0f, MaxHealth);
            EmitHealthSignals();
        }

        /// <summary>
        /// Menambah mata pengalaman (EXP) dan menyemak sama ada watak layak naik tahap.
        /// </summary>
        public void AddExp(int amount)
        {
            if (!IsPlayer || IsDead || amount <= 0) return;

            CurrentExp += amount;

            // Gelung while membolehkan naik lebih daripada 1 tahap serentak jika EXP sangat besar
            while (CurrentExp >= ExpToNextLevel)
            {
                CurrentExp -= ExpToNextLevel;
                LevelUp();
            }

            EventBus.Instance?.EmitSignal(EventBus.SignalName.PlayerExpGained, amount, CurrentExp, ExpToNextLevel);
        }

        private void LevelUp()
        {
            CurrentLevel++;
            MaxHealth += BaseStats.HealthPerLevel;
            CurrentHealth = MaxHealth; // Pulihkan HP penuh apabila naik tahap
            CurrentAttack += BaseStats.AttackPerLevel;
            CurrentDefense += BaseStats.DefensePerLevel;
            ExpToNextLevel = Mathf.RoundToInt(ExpToNextLevel * BaseStats.ExpGrowthMultiplier);

            EmitHealthSignals();
            EventBus.Instance?.EmitSignal(EventBus.SignalName.PlayerLeveledUp, CurrentLevel);
            EventBus.Instance?.EmitSignal(EventBus.SignalName.NotificationRequested, $"Congratulations! You reached Level {CurrentLevel}!");
        }

        private void Die()
        {
            IsDead = true;
            EmitSignal(SignalName.Died);

            if (IsPlayer)
            {
                EventBus.Instance?.EmitSignal(EventBus.SignalName.PlayerDied);
            }
        }

        private void EmitHealthSignals()
        {
            EmitSignal(SignalName.HealthChanged, CurrentHealth, MaxHealth);

            if (IsPlayer)
            {
                EventBus.Instance?.EmitSignal(EventBus.SignalName.PlayerHealthChanged, CurrentHealth, MaxHealth);
            }
        }
    }
}
