using Godot;
using System;

namespace RPG3D.Resources
{
    /// <summary>
    /// Custom Resource untuk mendefinisikan dialog seorang NPC.
    /// Baris dialog dipilih berdasarkan status quest berkaitan (Belum Mula, Aktif, Siap Serah, Selesai).
    /// </summary>
    [GlobalClass]
    public partial class DialogueData : Resource
    {
        [ExportGroup("NPC Identity")]
        [Export] public string NpcName { get; set; } = "Village Elder";

        [ExportGroup("Dialogue Lines")]
        [Export] public string[] GreetingLines { get; set; } = System.Array.Empty<string>();      // Sebelum quest diterima
        [Export] public string[] InProgressLines { get; set; } = System.Array.Empty<string>();   // Quest aktif tetapi belum selesai
        [Export] public string[] ReadyToTurnInLines { get; set; } = System.Array.Empty<string>(); // Objektif selesai, sedia serah
        [Export] public string[] CompletedLines { get; set; } = System.Array.Empty<string>();    // Quest telah diserahkan

        [ExportGroup("Linked Quest")]
        [Export] public QuestData AssociatedQuest { get; set; }
    }
}
