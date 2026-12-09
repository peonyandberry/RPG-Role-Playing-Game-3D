using Godot;
using System;

namespace RPG3D.Autoloads
{
    /// <summary>
    /// Menguruskan status global permainan seperti Pause, Mod Tetikus (Mouse Capture),
    /// dan pertukaran babak (Scene Transitions).
    /// </summary>
    public partial class GameManager : Node
    {
        public static GameManager Instance { get; private set; }

        public enum GameState
        {
            Playing,
            InMenu,     // Apabila Inventori / Quest Log dibuka
            InDialogue, // Apabila bercakap dengan NPC
            Paused,
            GameOver
        }

        public GameState CurrentState { get; private set; } = GameState.Playing;

        public override void _EnterTree()
        {
            if (Instance != null && Instance != this)
            {
                QueueFree();
                return;
            }
            Instance = this;

            // Pastikan GameManager tetap berjalan walaupun permainan di-pause
            ProcessMode = ProcessModeEnum.Always;
        }

        public override void _Ready()
        {
            SetGameState(GameState.Playing);
        }

        /// <summary>
        /// Menukar status permainan dan mengawal kursor tetikus secara automatik.
        /// </summary>
        public void SetGameState(GameState newState)
        {
            CurrentState = newState;

            switch (CurrentState)
            {
                case GameState.Playing:
                    GetTree().Paused = false;
                    Input.MouseMode = Input.MouseModeEnum.Captured;
                    break;

                case GameState.InMenu:
                case GameState.InDialogue:
                    GetTree().Paused = false; // Dunia tetap hidup, tetapi pergerakan pemain dikunci
                    Input.MouseMode = Input.MouseModeEnum.Visible;
                    break;

                case GameState.Paused:
                case GameState.GameOver:
                    GetTree().Paused = true;
                    Input.MouseMode = Input.MouseModeEnum.Visible;
                    break;
            }
        }
    }
}
