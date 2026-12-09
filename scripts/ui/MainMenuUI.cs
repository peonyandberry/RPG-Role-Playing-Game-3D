using Godot;
using RPG3D.Autoloads;
using System;
using System.Collections.Generic;

namespace RPG3D.UI
{
    /// <summary>
    /// Menu utama: latar slate gelap, tajuk permainan, butang mula, panduan kawalan, dan keluar.
    /// </summary>
    public partial class MainMenuUI : Control
    {
        private PanelContainer _controlsPopup;

        private static readonly StyleBoxFlat BackdropStyle = new StyleBoxFlat
        {
            BgColor = new Color(0.05f, 0.07f, 0.11f, 1.0f)
        };

        private static readonly StyleBoxFlat PanelStyle = new StyleBoxFlat
        {
            BgColor = new Color(0.09f, 0.11f, 0.16f, 0.96f),
            CornerRadiusTopLeft = 12,
            CornerRadiusTopRight = 12,
            CornerRadiusBottomLeft = 12,
            CornerRadiusBottomRight = 12,
            BorderColor = new Color(0.55f, 0.62f, 0.78f),
            BorderWidthLeft = 2,
            BorderWidthTop = 2,
            BorderWidthRight = 2,
            BorderWidthBottom = 2,
            ContentMarginLeft = 40,
            ContentMarginRight = 40,
            ContentMarginTop = 30,
            ContentMarginBottom = 30
        };

        public override void _Ready()
        {
            BuildLayout();
        }

        private void BuildLayout()
        {
            SetAnchorsPreset(Control.LayoutPreset.FullRect);

            // Latar gelap slate penuh skrin
            var backdrop = new PanelContainer();
            backdrop.AddThemeStyleboxOverride("panel", BackdropStyle);
            backdrop.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            AddChild(backdrop);

            // Panel menu tengah
            var menuPanel = new PanelContainer { Name = "MenuPanel" };
            menuPanel.AddThemeStyleboxOverride("panel", PanelStyle);
            menuPanel.SetAnchorsPreset(Control.LayoutPreset.Center);
            menuPanel.OffsetLeft = -240;
            menuPanel.OffsetRight = 240;
            menuPanel.OffsetTop = -240;
            menuPanel.OffsetBottom = 240;
            AddChild(menuPanel);

            var vbox = new VBoxContainer();
            vbox.AddThemeConstantOverride("separation", 16);
            menuPanel.AddChild(vbox);

            var title = new Label
            {
                Text = "VALLEY OF SLIMES",
                HorizontalAlignment = HorizontalAlignment.Center
            };
            title.AddThemeFontSizeOverride("font_size", 42);
            title.AddThemeColorOverride("font_color", new Color(0.95f, 0.85f, 0.45f));
            vbox.AddChild(title);

            var subtitle = new Label
            {
                Text = "3D ACTION RPG",
                HorizontalAlignment = HorizontalAlignment.Center
            };
            subtitle.AddThemeFontSizeOverride("font_size", 18);
            subtitle.AddThemeColorOverride("font_color", new Color(0.70f, 0.78f, 0.88f));
            vbox.AddChild(subtitle);

            var techLabel = new Label
            {
                Text = "Built with Godot 4 (.NET / C#)",
                HorizontalAlignment = HorizontalAlignment.Center
            };
            techLabel.AddThemeFontSizeOverride("font_size", 13);
            techLabel.AddThemeColorOverride("font_color", new Color(0.55f, 0.62f, 0.72f));
            vbox.AddChild(techLabel);

            var spacer = new Control { CustomMinimumSize = new Vector2(0, 14) };
            vbox.AddChild(spacer);

            var startButton = new Button { Text = "Start Adventure" };
            startButton.CustomMinimumSize = new Vector2(320, 46);
            startButton.Pressed += OnStartPressed;
            vbox.AddChild(startButton);

            var controlsButton = new Button { Text = "Controls & Guide" };
            controlsButton.CustomMinimumSize = new Vector2(320, 46);
            controlsButton.Pressed += OnControlsPressed;
            vbox.AddChild(controlsButton);

            var quitButton = new Button { Text = "Quit to Desktop" };
            quitButton.CustomMinimumSize = new Vector2(320, 46);
            quitButton.Pressed += OnQuitPressed;
            vbox.AddChild(quitButton);

            BuildControlsPopup();
        }

        private void BuildControlsPopup()
        {
            _controlsPopup = new PanelContainer { Name = "ControlsPopup", Visible = false };
            _controlsPopup.AddThemeStyleboxOverride("panel", PanelStyle);
            _controlsPopup.SetAnchorsPreset(Control.LayoutPreset.Center);
            _controlsPopup.OffsetLeft = -260;
            _controlsPopup.OffsetRight = 260;
            _controlsPopup.OffsetTop = -230;
            _controlsPopup.OffsetBottom = 230;
            AddChild(_controlsPopup);

            var vbox = new VBoxContainer();
            vbox.AddThemeConstantOverride("separation", 10);
            _controlsPopup.AddChild(vbox);

            var title = new Label { Text = "CONTROLS & GUIDE", HorizontalAlignment = HorizontalAlignment.Center };
            title.AddThemeFontSizeOverride("font_size", 24);
            title.AddThemeColorOverride("font_color", new Color(0.95f, 0.85f, 0.45f));
            vbox.AddChild(title);

            var controlsText = new Label
            {
                Text = "[WASD] — Move\n[Shift] — Sprint\n[Space] — Jump\n[Mouse] — Camera\n[LMB] — Attack\n[E] — Interact / Continue Dialogue\n[I] or [Tab] — Inventory\n[J] — Quest Log\n[ESC] — Pause",
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            controlsText.AddThemeFontSizeOverride("font_size", 16);
            controlsText.AddThemeColorOverride("font_color", new Color(0.88f, 0.91f, 0.95f));
            vbox.AddChild(controlsText);

            var guideText = new Label
            {
                Text = "Talk to the Village Elder to accept the quest, defeat 3 Forest Slimes in the arena, then return to claim your reward. Use Health Potions from your inventory to recover HP.",
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            guideText.AddThemeFontSizeOverride("font_size", 14);
            guideText.AddThemeColorOverride("font_color", new Color(0.70f, 0.78f, 0.88f));
            vbox.AddChild(guideText);

            var spacer = new Control { CustomMinimumSize = new Vector2(0, 8) };
            vbox.AddChild(spacer);

            var closeButton = new Button { Text = "Back" };
            closeButton.CustomMinimumSize = new Vector2(320, 40);
            closeButton.Pressed += () => _controlsPopup.Visible = false;
            vbox.AddChild(closeButton);
        }

        private void OnStartPressed()
        {
            GameManager.Instance.SetGameState(GameManager.GameState.Playing);
            GetTree().ChangeSceneToFile("res://scenes/levels/TestArena.tscn");
        }

        private void OnControlsPressed()
        {
            _controlsPopup.Visible = true;
        }

        private void OnQuitPressed()
        {
            GetTree().Quit();
        }
    }
}
