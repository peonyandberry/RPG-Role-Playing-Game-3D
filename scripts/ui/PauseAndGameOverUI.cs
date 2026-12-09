using Godot;
using RPG3D.Autoloads;
using System;

namespace RPG3D.UI
{
    /// <summary>
    /// Menu Pause (Resume / Restart / Quit) dan skrin Game Over ("Try Again").
    /// PausePanel dipapar automatik apabila GameState == Paused; GameOverPanel apabila pemain mati.
    /// </summary>
    public partial class PauseAndGameOverUI : Control
    {
        private PanelContainer _pausePanel;
        private PanelContainer _gameOverPanel;

        private static readonly StyleBoxFlat MenuPanelStyle = new StyleBoxFlat
        {
            BgColor = new Color(0.06f, 0.08f, 0.12f, 0.96f),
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
            ContentMarginTop = 28,
            ContentMarginBottom = 28
        };

        public override void _Ready()
        {
            Visible = false;
            BuildLayout();

            EventBus.Instance.PlayerDied += OnPlayerDied;
        }

        public override void _ExitTree()
        {
            EventBus.Instance.PlayerDied -= OnPlayerDied;
        }

        public override void _Process(double delta)
        {
            // PausePanel dipapar/ditutup mengikut status permainan semasa
            if (GameManager.Instance != null)
            {
                bool shouldShowPause = GameManager.Instance.CurrentState == GameManager.GameState.Paused;
                if (_pausePanel.Visible != shouldShowPause)
                {
                    _pausePanel.Visible = shouldShowPause;
                    Visible = _pausePanel.Visible || _gameOverPanel.Visible;
                }
            }
        }

        private void BuildLayout()
        {
            SetAnchorsPreset(Control.LayoutPreset.FullRect);

            var dim = new ColorRect { Color = new Color(0, 0, 0, 0.55f) };
            dim.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            AddChild(dim);

            BuildPausePanel();
            BuildGameOverPanel();
        }

        private void BuildPausePanel()
        {
            _pausePanel = new PanelContainer { Name = "PausePanel", Visible = false };
            _pausePanel.AddThemeStyleboxOverride("panel", MenuPanelStyle);
            _pausePanel.SetAnchorsPreset(Control.LayoutPreset.Center);
            _pausePanel.OffsetLeft = -180;
            _pausePanel.OffsetRight = 180;
            _pausePanel.OffsetTop = -170;
            _pausePanel.OffsetBottom = 170;
            AddChild(_pausePanel);

            var vbox = new VBoxContainer();
            vbox.AddThemeConstantOverride("separation", 14);
            _pausePanel.AddChild(vbox);

            var title = new Label { Text = "PAUSED", HorizontalAlignment = HorizontalAlignment.Center };
            title.AddThemeFontSizeOverride("font_size", 32);
            title.AddThemeColorOverride("font_color", new Color(0.95f, 0.85f, 0.45f));
            vbox.AddChild(title);

            var spacer = new Control { CustomMinimumSize = new Vector2(0, 10) };
            vbox.AddChild(spacer);

            var resumeButton = new Button { Text = "Resume" };
            resumeButton.CustomMinimumSize = new Vector2(280, 42);
            resumeButton.Pressed += OnResumePressed;
            vbox.AddChild(resumeButton);

            var restartButton = new Button { Text = "Restart Arena" };
            restartButton.CustomMinimumSize = new Vector2(280, 42);
            restartButton.Pressed += OnRestartPressed;
            vbox.AddChild(restartButton);

            var quitButton = new Button { Text = "Quit Game" };
            quitButton.CustomMinimumSize = new Vector2(280, 42);
            quitButton.Pressed += OnQuitPressed;
            vbox.AddChild(quitButton);

            var pauseMainMenuButton = new Button { Text = "Main Menu" };
            pauseMainMenuButton.CustomMinimumSize = new Vector2(280, 42);
            pauseMainMenuButton.Pressed += OnMainMenuPressed;
            vbox.AddChild(pauseMainMenuButton);
        }

        private void BuildGameOverPanel()
        {
            _gameOverPanel = new PanelContainer { Name = "GameOverPanel", Visible = false };
            _gameOverPanel.AddThemeStyleboxOverride("panel", MenuPanelStyle);
            _gameOverPanel.SetAnchorsPreset(Control.LayoutPreset.Center);
            _gameOverPanel.OffsetLeft = -180;
            _gameOverPanel.OffsetRight = 180;
            _gameOverPanel.OffsetTop = -140;
            _gameOverPanel.OffsetBottom = 140;
            AddChild(_gameOverPanel);

            var vbox = new VBoxContainer();
            vbox.AddThemeConstantOverride("separation", 14);
            _gameOverPanel.AddChild(vbox);

            var title = new Label { Text = "YOU HAVE FALLEN", HorizontalAlignment = HorizontalAlignment.Center };
            title.AddThemeFontSizeOverride("font_size", 34);
            title.AddThemeColorOverride("font_color", new Color(0.90f, 0.25f, 0.25f));
            vbox.AddChild(title);

            var subtitle = new Label { Text = "The battle is lost... but not the war.", HorizontalAlignment = HorizontalAlignment.Center };
            subtitle.AddThemeFontSizeOverride("font_size", 15);
            subtitle.AddThemeColorOverride("font_color", new Color(0.80f, 0.84f, 0.90f));
            vbox.AddChild(subtitle);

            var spacer = new Control { CustomMinimumSize = new Vector2(0, 10) };
            vbox.AddChild(spacer);

            var tryAgainButton = new Button { Text = "Try Again" };
            tryAgainButton.CustomMinimumSize = new Vector2(280, 42);
            tryAgainButton.Pressed += OnTryAgainPressed;
            vbox.AddChild(tryAgainButton);

            var gameOverMainMenuButton = new Button { Text = "Main Menu" };
            gameOverMainMenuButton.CustomMinimumSize = new Vector2(280, 42);
            gameOverMainMenuButton.Pressed += OnMainMenuPressed;
            vbox.AddChild(gameOverMainMenuButton);
        }

        private void OnResumePressed()
        {
            GameManager.Instance.SetGameState(GameManager.GameState.Playing);
        }

        private void OnRestartPressed()
        {
            GameManager.Instance.SetGameState(GameManager.GameState.Playing);
            GetTree().ReloadCurrentScene();
        }

        private void OnQuitPressed()
        {
            GetTree().Quit();
        }

        private void OnMainMenuPressed()
        {
            _pausePanel.Visible = false;
            _gameOverPanel.Visible = false;
            GameManager.Instance.SetGameState(GameManager.GameState.Playing);
            GetTree().ChangeSceneToFile("res://scenes/ui/MainMenu.tscn");
        }

        private void OnTryAgainPressed()
        {
            _gameOverPanel.Visible = false;
            Visible = false;
            GameManager.Instance.SetGameState(GameManager.GameState.Playing);
            GetTree().ReloadCurrentScene();
        }

        private void OnPlayerDied()
        {
            _gameOverPanel.Visible = true;
            Visible = true;
        }
    }
}
