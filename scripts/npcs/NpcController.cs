using Godot;
using RPG3D.Autoloads;
using RPG3D.Components;
using RPG3D.Resources;
using System;

namespace RPG3D.NPCs
{
    /// <summary>
    /// NPC asas yang boleh berinteraksi dengan pemain melalui InteractableComponent
    /// dan memulakan dialog melalui DialogueManager.
    /// </summary>
    public partial class NpcController : CharacterBody3D
    {
        [ExportGroup("NPC Identity")]
        [Export] public string NpcId { get; set; } = "npc_village_elder";
        [Export] public DialogueData Dialogue { get; set; }

        public override void _Ready()
        {
            var interactable = GetNode<InteractableComponent>("InteractableComponent");
            interactable.Interacted += OnInteracted;
        }

        private void OnInteracted(Node3D interactor)
        {
            DialogueManager.Instance?.StartNpcDialogue(Dialogue, interactor);

            // Kemas kini kemajuan quest jenis "TalkToNpc" (jika ada quest berkenaan)
            QuestManager.Instance?.UpdateProgress(QuestData.QuestObjectiveType.TalkToNpc, NpcId, 1);
        }
    }
}
