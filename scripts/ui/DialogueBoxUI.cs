using Godot;
using RPG3D.Autoloads;
using System;

namespace RPG3D.UI
{
    /// <summary>
    /// Kotak dialog bawah skrin: nama penceramah, teks baris semasa, dan penunjuk halaman.
    /// Mendengar isyarat DialogueStarted / DialogueLineUpdated / DialogueEnded daripada EventBus.
    /// </summary>
    public partial class DialogueBoxUI : Control
    {
        private Label _speakerLabel;
        private Label _dialogueLabel;
        private Label _pageLabel;

        private static readonly StyleBoxFlat PanelStyle = new StyleBoxFlat
        {
            BgColor = new Color(0.07f, 0.09f, 0.13f, 0.92f),
            CornerRadiusTopLeft = 10,
            CornerRadiusTopRight = 10,
            CornerRadiusBottomLeft = 10,
            CornerRadiusBottomRight = 10,
            BorderColor = new Color(0.55f, 0.62f, 0.78f),
            BorderWidthLeft = 2,
            BorderWidthTop = 2,
            BorderWidthRight = 2,
            BorderWidthBottom = 2,
            ContentMarginLeft = 24,
            ContentMarginRight = 24,
            ContentMarginTop = 16,
            ContentMarginBottom = 16
        };

        public override void _Ready()
        {
            Visible = false;
            BuildLayout();

            EventBus.Instance.DialogueStarted += OnDialogueStarted;
            EventBus.Instance.DialogueLineUpdated += OnDialogueLineUpdated;
            EventBus.Instance.DialogueEnded += OnDialogueEnded;
        }

        public override void _ExitTree()
        {
            EventBus.Instance.DialogueStarted -= OnDialogueStarted;
            EventBus.Instance.DialogueLineUpdated -= OnDialogueLineUpdated;
            EventBus.Instance.DialogueEnded -= OnDialogueEnded;
        }

        private void BuildLayout()
        {
            SetAnchorsPreset(Control.LayoutPreset.FullRect);
            MouseFilter = MouseFilterEnum.Ignore;

            var panel = new PanelContainer { Name = "DialoguePanel" };
            panel.AddThemeStyleboxOverride("panel", PanelStyle);
            panel.SetAnchorsPreset(Control.LayoutPreset.CenterBottom);
            panel.OffsetLeft = -420;
            panel.OffsetRight = 420;
            panel.OffsetTop = -190;
            panel.OffsetBottom = -70;
            AddChild(panel);

            var vbox = new VBoxContainer();
            vbox.AddThemeConstantOverride("separation", 8);
            panel.AddChild(vbox);

            _speakerLabel = new Label { Text = "NPC" };
            _speakerLabel.AddThemeFontSizeOverride("font_size", 20);
            _speakerLabel.AddThemeColorOverride("font_color", new Color(0.95f, 0.85f, 0.45f));
            vbox.AddChild(_speakerLabel);

            _dialogueLabel = new Label { Text = "", AutowrapMode = TextServer.AutowrapMode.WordSmart };
            _dialogueLabel.AddThemeFontSizeOverride("font_size", 17);
            _dialogueLabel.AddThemeColorOverride("font_color", new Color(0.94f, 0.95f, 0.97f));
            _dialogueLabel.CustomMinimumSize = new Vector2(760, 60);
            vbox.AddChild(_dialogueLabel);

            _pageLabel = new Label { Text = "(1/1) [E / Space] Continue", HorizontalAlignment = HorizontalAlignment.Right };
            _pageLabel.AddThemeFontSizeOverride("font_size", 13);
            _pageLabel.AddThemeColorOverride("font_color", new Color(0.65f, 0.72f, 0.82f));
            vbox.AddChild(_pageLabel);
        }

        private void OnDialogueStarted(string npcName)
        {
            Visible = true;
            _speakerLabel.Text = npcName;
            _dialogueLabel.Text = "";
        }

        private void OnDialogueLineUpdated(string speakerName, string lineText, int currentIndex, int totalLines)
        {
            _speakerLabel.Text = speakerName;
            _dialogueLabel.Text = lineText;
            _pageLabel.Text = $"({currentIndex + 1}/{totalLines}) [E / Space] Continue";
        }

        private void OnDialogueEnded()
        {
            Visible = false;
        }
    }
}
