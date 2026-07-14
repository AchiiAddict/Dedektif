using UnityEngine;

[CreateAssetMenu(fileName = "YeniDialogueNode", menuName = "Dedektif Oyunu/NPC/Dialogue Node")]
public class DialogueNode : ScriptableObject
{
    [Header("Sorgu Odasi Ayarlari")]
    public bool sorguyuBaslat;
    public bool sorguyuBitir;

    [TextArea(2, 5)]
    public string npcText;

    public DialogueChoice[] secenekler;
}