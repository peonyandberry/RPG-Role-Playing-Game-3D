using Godot;
using RPG3D.Autoloads;
using System;
using System.Collections.Generic;

namespace RPG3D.UI
{
    /// <summary>
    /// HUD utama: bar HP/EXP, penjejak quest aktif, suapan notifikasi (toast), dan petunjuk kawalan.
    /// Semua panel dibina secara programatik menggunakan StyleBoxFlat.
    /// </summary>
    public partial class HudController : Control
    {
        private Label _levelLabel;
        private ProgressBar _healthBar;
        private Label _healthLabel;
        private ProgressBar _expBar;
        private Label _expLabel;
        private PanelContainer _questTrackerPanel;
        private Label _questTitleLabel;
        private Label _questProgressLabel;
        private VBoxContainer _notificationFeed;

        private static readonly StyleBoxFlat PanelStyle = CreatePanelStyle(new Color(0.08f, 0.10f, 0.14f, 0.85f));
        private static readonly StyleBoxFlat ProgressBarBack = CreatePanelStyle(new Color(0.15f, 0.17f, 0.22f, 0.95f));
        private static readonly StyleBoxFlat HealthFill = CreatePanelStyle(new Color(0.78f, 0.22f, 0.25f));
        private static readonly StyleBoxFlat ExpFill = CreatePanelStyle(new Color(0.25f, 0.55f, 0.90f));

        private static StyleBoxFlat CreatePanelStyle(Color color)
        {
            return new StyleBoxFlat
            {
                BgColor = color,
                CornerRadiusTopLeft = 6,
                CornerRadiusTopRight = 6,
                CornerRadiusBottomLeft = 6,
                CornerRadiusBottomRight = 6,
                BorderColor = new Color(0.35f, 0.42f, 0.55f, 0.9f),
                BorderWidthLeft = 1,
                BorderWidthTop = 1,
                BorderWidthRight = 1,
                BorderWidthBottom = 1,
                ContentMarginLeft = 10,
                ContentMarginRight = 10,
                ContentMarginTop = 8,
                ContentMarginBottom = 8
            };
        }

        public override void _Ready()
        {
            BuildLayout();

            EventBus.Instance.PlayerHealthChanged += OnPlayerHealthChanged;
            EventBus.Instance.PlayerExpGained += OnPlayerExpGained;
            EventBus.Instance.PlayerLeveledUp += OnPlayerLeveledUp;
            EventBus.Instance.QuestAccepted += OnQuestAccepted;
            EventBus.Instance.QuestProgressUpdated += OnQuestProgressUpdated;
            EventBus.Instance.QuestCompleted += OnQuestCompleted;
            EventBus.Instance.NotificationRequested += OnNotificationRequested;

            // Memulakan bar daripada status semasa pemain
            var player = GetTree().GetFirstNodeInGroup("player") as Player.PlayerController;
            if (player?.Stats != null)
            {
                UpdateHealth(player.Stats.CurrentHealth, player.Stats.MaxHealth);
                UpdateExp(player.Stats.CurrentExp, player.Stats.ExpToNextLevel);
                _levelLabel.Text = $"Lv. {player.Stats.CurrentLevel}";
            }
            RefreshQuestTracker();
        }

        public override void _ExitTree()
        {
            EventBus.Instance.PlayerHealthChanged -= OnPlayerHealthChanged;
            EventBus.Instance.PlayerExpGained -= OnPlayerExpGained;
            EventBus.Instance.PlayerLeveledUp -= OnPlayerLeveledUp;
            EventBus.Instance.QuestAccepted -= OnQuestAccepted;
            EventBus.Instance.QuestProgressUpdated -= OnQuestProgressUpdated;
            EventBus.Instance.QuestCompleted -= OnQuestCompleted;
            EventBus.Instance.NotificationRequested -= OnNotificationRequested;
        }

        private void BuildLayout()
        {
            SetAnchorsPreset(Control.LayoutPreset.FullRect);
            MouseFilter = MouseFilterEnum.Ignore;

            // --- Panel status pemain (kiri atas) ---
            var statsPanel = new PanelContainer { Name = "StatsPanel" };
            statsPanel.AddThemeStyleboxOverride("panel", PanelStyle);
            statsPanel.SetAnchorsPreset(Control.LayoutPreset.TopLeft);
            statsPanel.Position = new Vector2(16, 16);
            statsPanel.MouseFilter = MouseFilterEnum.Ignore;
            AddChild(statsPanel);

            var statsVBox = new VBoxContainer();
            statsPanel.AddChild(statsVBox);

            _levelLabel = new Label { Text = "Lv. 1" };
            _levelLabel.AddThemeFontSizeOverride("font_size", 22);
            _levelLabel.AddThemeColorOverride("font_color", new Color(0.95f, 0.85f, 0.45f));
            statsVBox.AddChild(_levelLabel);

            _healthBar = new ProgressBar { MinValue = 0, MaxValue = 100, Value = 100, CustomMinimumSize = new Vector2(240, 22), ShowPercentage = false };
            _healthBar.AddThemeStyleboxOverride("background", ProgressBarBack);
            _healthBar.AddThemeStyleboxOverride("fill", HealthFill);
            statsVBox.AddChild(_healthBar);
            _healthLabel = new Label { Text = "100 / 100 HP" };
            _healthLabel.AddThemeFontSizeOverride("font_size", 13);
            statsVBox.AddChild(_healthLabel);

            _expBar = new ProgressBar { MinValue = 0, MaxValue = 100, Value = 0, CustomMinimumSize = new Vector2(240, 14), ShowPercentage = false };
            _expBar.AddThemeStyleboxOverride("background", ProgressBarBack);
            _expBar.AddThemeStyleboxOverride("fill", ExpFill);
            statsVBox.AddChild(_expBar);
            _expLabel = new Label { Text = "0 / 100 EXP" };
            _expLabel.AddThemeFontSizeOverride("font_size", 13);
            statsVBox.AddChild(_expLabel);

            // --- Penjejak quest aktif (kanan atas) ---
            _questTrackerPanel = new PanelContainer { Name = "QuestTracker" };
            _questTrackerPanel.AddThemeStyleboxOverride("panel", PanelStyle);
            _questTrackerPanel.SetAnchorsPreset(Control.LayoutPreset.TopRight);
            _questTrackerPanel.OffsetLeft = -280;
            _questTrackerPanel.OffsetTop = 16;
            _questTrackerPanel.OffsetRight = -16;
            _questTrackerPanel.MouseFilter = MouseFilterEnum.Ignore;
            AddChild(_questTrackerPanel);

            var questVBox = new VBoxContainer();
            _questTrackerPanel.AddChild(questVBox);

            var trackerHeader = new Label { Text = "ACTIVE QUEST" };
            trackerHeader.AddThemeFontSizeOverride("font_size", 14);
            trackerHeader.AddThemeColorOverride("font_color", new Color(0.65f, 0.80f, 0.95f));
            questVBox.AddChild(trackerHeader);

            _questTitleLabel = new Label { Text = "No Active Quest", AutowrapMode = TextServer.AutowrapMode.WordSmart };
            _questTitleLabel.AddThemeFontSizeOverride("font_size", 16);
            questVBox.AddChild(_questTitleLabel);

            _questProgressLabel = new Label { Text = "" };
            _questProgressLabel.AddThemeFontSizeOverride("font_size", 13);
            questVBox.AddChild(_questProgressLabel);

            // --- Suapan notifikasi (tengah atas) ---
            _notificationFeed = new VBoxContainer { Name = "NotificationFeed" };
            _notificationFeed.SetAnchorsPreset(Control.LayoutPreset.CenterTop);
            _notificationFeed.OffsetLeft = -220;
            _notificationFeed.OffsetRight = 220;
            _notificationFeed.OffsetTop = 16;
            _notificationFeed.AddThemeConstantOverride("separation", 6);
            _notificationFeed.MouseFilter = MouseFilterEnum.Ignore;
            _notificationFeed.Alignment = BoxContainer.AlignmentMode.Begin;
            AddChild(_notificationFeed);

            // --- Petunjuk kawalan (bawah tengah) ---
            var hintPanel = new PanelContainer { Name = "ControlsHint" };
            hintPanel.AddThemeStyleboxOverride("panel", PanelStyle);
            hintPanel.SetAnchorsPreset(Control.LayoutPreset.CenterBottom);
            hintPanel.OffsetTop = -50;
            hintPanel.OffsetBottom = -16;
            hintPanel.OffsetLeft = -460;
            hintPanel.OffsetRight = 460;
            hintPanel.MouseFilter = MouseFilterEnum.Ignore;
            AddChild(hintPanel);

            var hintLabel = new Label
            {
                Text = "[WASD] Move  |  [Shift] Sprint  |  [Space] Jump  |  [LMB] Attack  |  [E] Interact  |  [I] Inventory  |  [J] Quests  |  [ESC] Pause",
                HorizontalAlignment = HorizontalAlignment.Center,
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            hintLabel.AddThemeFontSizeOverride("font_size", 13);
            hintLabel.AddThemeColorOverride("font_color", new Color(0.80f, 0.84f, 0.90f));
            hintPanel.AddChild(hintLabel);
        }

        private void UpdateHealth(float current, float max)
        {
            _healthBar.MaxValue = max;
            _healthBar.Value = current;
            _healthLabel.Text = $"{Mathf.RoundToInt(current)} / {Mathf.RoundToInt(max)} HP";
        }

        private void UpdateExp(int current, int toNext)
        {
            _expBar.MaxValue = toNext;
            _expBar.Value = current;
            _expLabel.Text = $"{current} / {toNext} EXP";
        }

        private void RefreshQuestTracker()
        {
            if (QuestManager.Instance == null || QuestManager.Instance.ActiveQuests.Count == 0)
            {
                _questTitleLabel.Text = "No Active Quest";
                _questProgressLabel.Text = "";
                return;
            }

            foreach (var progress in QuestManager.Instance.ActiveQuests.Values)
            {
                _questTitleLabel.Text = progress.Data.Title;
                _questProgressLabel.Text = progress.IsCompleted
                    ? "Ready to Turn In!"
                    : $"{progress.Data.Description}  ({progress.CurrentAmount} / {progress.Data.TargetAmount})";
                break; // paparkan quest aktif pertama sahaja
            }
        }

        private void OnPlayerHealthChanged(float current, float max) => UpdateHealth(current, max);

        private void OnPlayerExpGained(int amount, int currentExp, int nextLevelExp) => UpdateExp(currentExp, nextLevelExp);

        private void OnPlayerLeveledUp(int newLevel)
        {
            _levelLabel.Text = $"Lv. {newLevel}";
            ShowToast($"LEVEL UP! You are now Level {newLevel}!", new Color(0.95f, 0.80f, 0.25f, 0.92f));
        }

        private void OnQuestAccepted(string questId) => RefreshQuestTracker();

        private void OnQuestProgressUpdated(string questId, int currentAmount, int targetAmount) => RefreshQuestTracker();

        private void OnQuestCompleted(string questId)
        {
            RefreshQuestTracker();
        }

        private void OnNotificationRequested(string message)
        {
            ShowToast(message, new Color(0.08f, 0.10f, 0.14f, 0.85f));
        }

        private void ShowToast(string message, Color backgroundColor)
        {
            var toastPanel = new PanelContainer();
            var style = CreatePanelStyle(backgroundColor);
            toastPanel.AddThemeStyleboxOverride("panel", style);
            toastPanel.MouseFilter = MouseFilterEnum.Ignore;

            var label = new Label { Text = message, AutowrapMode = TextServer.AutowrapMode.WordSmart };
            label.AddThemeFontSizeOverride("font_size", 14);
            label.AddThemeColorOverride("font_color", new Color(0.95f, 0.96f, 0.98f));
            toastPanel.AddChild(label);

            _notificationFeed.AddChild(toastPanel);

            FadeAndFreeToast(toastPanel);
        }

        private async void FadeAndFreeToast(Control toast)
        {
            await ToSignal(GetTree().CreateTimer(3.5f), SceneTreeTimer.SignalName.Timeout);
            if (!IsInstanceValid(toast)) return;

            Tween fade = toast.CreateTween();
            fade.TweenProperty(toast, "modulate", new Color(1, 1, 1, 0), 0.5f);
            fade.TweenCallback(Callable.From(() => toast.QueueFree()));
        }
    }
}
