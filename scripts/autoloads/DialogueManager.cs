using Godot;
using RPG3D.Components;
using RPG3D.Player;
using RPG3D.Resources;
using System;

namespace RPG3D.Autoloads
{
    /// <summary>
    /// Menguruskan sesi dialog NPC: memilih baris dialog berdasarkan status quest,
    /// mengawal pemajuan baris (advance), dan menjalankan tindakan selepas dialog
    /// (menerima quest / menyerahkan quest untuk ganjaran).
    /// </summary>
    public partial class DialogueManager : Node
    {
        public static DialogueManager Instance { get; private set; }

        private string[] _currentLines = Array.Empty<string>();
        private int _currentLineIndex = 0;
        private DialogueData _activeDialogue = null;
        private Node3D _interactor = null;
        private Action _onDialogueFinishedCallback = null;
        private bool _isDialogueActive = false;

        public bool IsDialogueActive => _isDialogueActive;

        public override void _EnterTree()
        {
            if (Instance != null && Instance != this)
            {
                QueueFree();
                return;
            }
            Instance = this;
        }

        public override void _UnhandledInput(InputEvent @event)
        {
            // Semasa dialog aktif, butang [E] atau Enter mengemas kini baris seterusnya
            if (!_isDialogueActive) return;
            if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.InDialogue) return;

            if (@event.IsActionPressed("interact") || @event.IsActionPressed("ui_accept"))
            {
                AdvanceDialogue();
            }
        }

        /// <summary>
        /// Memulakan dialog NPC dan memilih set baris berdasarkan status quest berkaitan.
        /// </summary>
        public void StartNpcDialogue(DialogueData data, Node3D interactor)
        {
            if (data == null || _isDialogueActive) return;

            _activeDialogue = data;
            _interactor = interactor;
            _onDialogueFinishedCallback = null;
            _currentLineIndex = 0;

            QuestManager questManager = QuestManager.Instance;
            QuestManager.QuestProgress progress = null;

            if (data.AssociatedQuest != null && questManager != null)
            {
                questManager.ActiveQuests.TryGetValue(data.AssociatedQuest.QuestId, out progress);
            }

            if (progress == null)
            {
                // Quest belum pernah diambil (atau tiada quest berkaitan)
                _currentLines = data.GreetingLines;
                if (data.AssociatedQuest != null)
                {
                    _onDialogueFinishedCallback = () => questManager?.AcceptQuest(data.AssociatedQuest);
                }
            }
            else if (progress.IsTurnedIn)
            {
                _currentLines = data.CompletedLines;
            }
            else if (progress.IsCompleted)
            {
                // Objektif selesai - sedia untuk serah quest dan terima ganjaran
                _currentLines = data.ReadyToTurnInLines;
                _onDialogueFinishedCallback = () =>
                {
                    if (_interactor is PlayerController player)
                    {
                        questManager?.CompleteAndClaimReward(
                            data.AssociatedQuest.QuestId,
                            player.Stats,
                            player.Inventory);
                    }
                };
            }
            else
            {
                _currentLines = data.InProgressLines;
            }

            // Kunci pergerakan pemain dan tunjukkan kursor semasa dialog
            GameManager.Instance?.SetGameState(GameManager.GameState.InDialogue);
            EventBus.Instance?.EmitSignal(EventBus.SignalName.DialogueStarted, data.NpcName);

            if (_currentLines.Length > 0)
            {
                AdvanceDialogue();
            }
            else
            {
                EndDialogue();
            }
        }

        /// <summary>
        /// Memaparkan baris semasa dan memajukan penunjuk ke baris seterusnya.
        /// </summary>
        public void AdvanceDialogue()
        {
            if (_currentLineIndex >= _currentLines.Length)
            {
                EndDialogue();
                return;
            }

            string line = _currentLines[_currentLineIndex];

            EventBus.Instance?.EmitSignal(
                EventBus.SignalName.DialogueLineUpdated,
                _activeDialogue.NpcName,
                line,
                _currentLineIndex,
                _currentLines.Length);

            // Paparkan dialog sebagai notifikasi (boleh dibaca sebelum UI dialog Fasa 6 siap)
            EventBus.Instance?.EmitSignal(
                EventBus.SignalName.NotificationRequested,
                $"{_activeDialogue.NpcName}: \"{line}\"");

            _currentLineIndex++;
        }

        private void EndDialogue()
        {
            _isDialogueActive = false;

            EventBus.Instance?.EmitSignal(EventBus.SignalName.DialogueEnded);
            GameManager.Instance?.SetGameState(GameManager.GameState.Playing);

            // Jalankan tindakan selepas dialog (terima quest / serah quest)
            _onDialogueFinishedCallback?.Invoke();
            _onDialogueFinishedCallback = null;

            _activeDialogue = null;
            _interactor = null;
            _currentLines = Array.Empty<string>();
        }
    }
}
