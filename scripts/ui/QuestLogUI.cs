using Godot;
using RPG3D.Autoloads;
using System;
using System.Collections.Generic;

namespace RPG3D.UI
{
    /// <summary>
    /// Jurnal misi: menyenaraikan quest aktif dan selesai bersama status, kemajuan, dan ganjaran.
    /// Dibuka/tutup dengan butang J (menukar GameState ke/daripada InMenu).
    /// </summary>
    public partial class QuestLogUI : Control
    {
        private VBoxContainer _questListContainer;

        private static readonly StyleBoxFlat PanelStyle = new StyleBoxFlat
        {
            BgColor = new Color(0.07f, 0.09f, 0.13f, 0.94f),
            CornerRadiusTopLeft = 10,
            CornerRadiusTopRight = 10,
            CornerRadiusBottomLeft = 10,
            CornerRadiusBottomRight = 10,
            BorderColor = new Color(0.55f, 0.62f, 0.78f),
            BorderWidthLeft = 2,
            BorderWidthTop = 2,
            BorderWidthRight = 2,
            BorderWidthBottom = 2,
            ContentMarginLeft = 20,
            ContentMarginRight = 20,
            ContentMarginTop = 16,
            ContentMarginBottom = 16
        };

        private static readonly StyleBoxFlat EntryStyle = new StyleBoxFlat
        {
            BgColor = new Color(0.14f, 0.17f, 0.23f, 0.95f),
            CornerRadiusTopLeft = 6,
            CornerRadiusTopRight = 6,
            CornerRadiusBottomLeft = 6,
            CornerRadiusBottomRight = 6,
            ContentMarginLeft = 14,
            ContentMarginRight = 14,
            ContentMarginTop = 10,
            ContentMarginBottom = 10
        };

        public override void _Ready()
        {
            Visible = false;
            BuildLayout();
        }

        private void BuildLayout()
        {
            SetAnchorsPreset(Control.LayoutPreset.FullRect);

            var dim = new ColorRect { Color = new Color(0, 0, 0, 0.45f) };
            dim.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            AddChild(dim);

            var panel = new PanelContainer { Name = "QuestLogPanel" };
            panel.AddThemeStyleboxOverride("panel", PanelStyle);
            panel.SetAnchorsPreset(Control.LayoutPreset.Center);
            panel.OffsetLeft = -340;
            panel.OffsetRight = 340;
            panel.OffsetTop = -300;
            panel.OffsetBottom = 300;
            AddChild(panel);

            var vbox = new VBoxContainer();
            vbox.AddThemeConstantOverride("separation", 12);
            panel.AddChild(vbox);

            var title = new Label { Text = "QUEST LOG" };
            title.AddThemeFontSizeOverride("font_size", 26);
            title.AddThemeColorOverride("font_color", new Color(0.95f, 0.85f, 0.45f));
            vbox.AddChild(title);

            var scroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
            scroll.SizeFlagsVertical = Control.SizeFlags.Expand;
            vbox.AddChild(scroll);

            _questListContainer = new VBoxContainer();
            _questListContainer.AddThemeConstantOverride("separation", 10);
            _questListContainer.SizeFlagsHorizontal = Control.SizeFlags.Expand;
            scroll.AddChild(_questListContainer);

            var footerRow = new HBoxContainer();
            footerRow.Alignment = BoxContainer.AlignmentMode.End;
            vbox.AddChild(footerRow);

            var closeButton = new Button { Text = "Close [J]" };
            closeButton.CustomMinimumSize = new Vector2(120, 36);
            closeButton.Pressed += Close;
            footerRow.AddChild(closeButton);
        }

        public override void _UnhandledInput(InputEvent @event)
        {
            if (@event.IsActionPressed("toggle_quest_log"))
            {
                if (GameManager.Instance == null) return;

                if (!Visible && GameManager.Instance.CurrentState == GameManager.GameState.Playing)
                {
                    Open();
                }
                else if (Visible && GameManager.Instance.CurrentState == GameManager.GameState.InMenu)
                {
                    Close();
                }
            }
        }

        private void Open()
        {
            Visible = true;
            GameManager.Instance.SetGameState(GameManager.GameState.InMenu);
            RefreshContents();
        }

        private void Close()
        {
            Visible = false;
            GameManager.Instance.SetGameState(GameManager.GameState.Playing);
        }

        private void RefreshContents()
        {
            foreach (var child in _questListContainer.GetChildren())
            {
                child.QueueFree();
            }

            if (QuestManager.Instance == null)
            {
                var emptyLabel = new Label { Text = "No quests yet. Talk to the Village Elder!" };
                emptyLabel.AddThemeFontSizeOverride("font_size", 15);
                _questListContainer.AddChild(emptyLabel);
                return;
            }

            // Senaraikan quest aktif dahulu, kemudian quest yang telah diserahkan
            var activeEntries = new List<(string title, string desc, string status, string progress, string reward)>();
            var completedEntries = new List<(string title, string desc, string status, string progress, string reward)>();

            foreach (var progress in QuestManager.Instance.ActiveQuests.Values)
            {
                string status = progress.IsCompleted ? "Ready to Turn In" : "In Progress";
                string progressText = $"{progress.CurrentAmount} / {progress.Data.TargetAmount}";
                activeEntries.Add((progress.Data.Title, progress.Data.Description, status, progressText, BuildRewardText(progress.Data)));
            }

            foreach (var questId in QuestManager.Instance.GetCompletedQuestIds())
            {
                // Quest yang telah diserahkan - paparkan maklumat asas sahaja
                completedEntries.Add((questId, "", "Completed", "", ""));
            }

            foreach (var entry in activeEntries)
            {
                _questListContainer.AddChild(BuildQuestEntryPanel(entry.title, entry.desc, entry.status, entry.progress, entry.reward, new Color(0.25f, 0.55f, 0.90f)));
            }

            foreach (var entry in completedEntries)
            {
                _questListContainer.AddChild(BuildQuestEntryPanel(entry.title, entry.desc, entry.status, entry.progress, entry.reward, new Color(0.35f, 0.75f, 0.45f)));
            }

            if (activeEntries.Count == 0 && completedEntries.Count == 0)
            {
                var emptyLabel = new Label { Text = "No quests yet. Talk to the Village Elder!" };
                emptyLabel.AddThemeFontSizeOverride("font_size", 15);
                _questListContainer.AddChild(emptyLabel);
            }
        }

        private string BuildRewardText(QuestManager.QuestProgress progress) => BuildRewardText(progress.Data);

        private string BuildRewardText(Resources.QuestData data)
        {
            var parts = new List<string> { $"+{data.ExpReward} EXP" };
            if (data.ItemReward != null)
            {
                parts.Add($"{data.ItemRewardQuantity}x {data.ItemReward.ItemName}");
            }
            return "Reward: " + string.Join(", ", parts);
        }

        private PanelContainer BuildQuestEntryPanel(string title, string desc, string status, string progress, string reward, Color statusColor)
        {
            var entryPanel = new PanelContainer();
            entryPanel.AddThemeStyleboxOverride("panel", EntryStyle);
            _questListContainer.AddChild(entryPanel);

            var vbox = new VBoxContainer();
            vbox.AddThemeConstantOverride("separation", 4);
            entryPanel.AddChild(vbox);

            var headerRow = new HBoxContainer();
            vbox.AddChild(headerRow);

            var titleLabel = new Label { Text = title, SizeFlagsHorizontal = SizeFlags.Expand };
            titleLabel.AddThemeFontSizeOverride("font_size", 18);
            headerRow.AddChild(titleLabel);

            var statusLabel = new Label { Text = status };
            statusLabel.AddThemeFontSizeOverride("font_size", 14);
            statusLabel.AddThemeColorOverride("font_color", statusColor);
            headerRow.AddChild(statusLabel);

            if (!string.IsNullOrEmpty(desc))
            {
                var descLabel = new Label { Text = desc, AutowrapMode = TextServer.AutowrapMode.WordSmart };
                descLabel.AddThemeFontSizeOverride("font_size", 14);
                descLabel.AddThemeColorOverride("font_color", new Color(0.80f, 0.84f, 0.90f));
                vbox.AddChild(descLabel);
            }

            var bottomRow = new HBoxContainer();
            bottomRow.Alignment = BoxContainer.AlignmentMode.End;
            vbox.AddChild(bottomRow);

            var progressLabel = new Label { Text = progress, SizeFlagsHorizontal = SizeFlags.Expand };
            progressLabel.AddThemeFontSizeOverride("font_size", 13);
            bottomRow.AddChild(progressLabel);

            var rewardLabel = new Label { Text = reward };
            rewardLabel.AddThemeFontSizeOverride("font_size", 13);
            rewardLabel.AddThemeColorOverride("font_color", new Color(0.95f, 0.85f, 0.45f));
            bottomRow.AddChild(rewardLabel);

            return entryPanel;
        }
    }
}
