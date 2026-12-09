using Godot;
using RPG3D.Autoloads;
using System;

namespace RPG3D.Components
{
    /// <summary>
    /// Komponen interaksi modular (Area3D) untuk NPC, Peti, atau Item.
    /// Mengesan pemain di dalam kawasan dan memancarkan isyarat Interacted apabila butang [E] ditekan.
    /// </summary>
    public partial class InteractableComponent : Area3D
    {
        [Signal]
        public delegate void InteractedEventHandler(Node3D interactor);

        [ExportGroup("Interaction Settings")]
        [Export] public string PromptMessage { get; set; } = "[E] Talk";

        private bool _playerInside = false;

        public override void _Ready()
        {
            BodyEntered += OnBodyEntered;
            BodyExited += OnBodyExited;
        }

        private void OnBodyEntered(Node3D body)
        {
            if (body.IsInGroup("player"))
            {
                _playerInside = true;
                EventBus.Instance?.EmitSignal(EventBus.SignalName.NotificationRequested, PromptMessage);
            }
        }

        private void OnBodyExited(Node3D body)
        {
            if (body.IsInGroup("player"))
            {
                _playerInside = false;
            }
        }

        public override void _UnhandledInput(InputEvent @event)
        {
            if (!_playerInside) return;
            if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

            if (@event.IsActionPressed("interact"))
            {
                var players = GetTree().GetNodesInGroup("player");
                if (players.Count > 0 && players[0] is Node3D player)
                {
                    EmitSignal(SignalName.Interacted, player);
                }
            }
        }
    }
}
