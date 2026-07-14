using UnityEngine;

public class PickupItem : MonoBehaviour
{
    [Tooltip("Sadece þu üçünden birini tam olarak böyle yaz: KulakCopu, Kamera, Kagit")]
    public string esyaTipi;

    public void GoreveBildir()
    {
        // KONSOLA YAZI BASIYORUZ: Bu yazý konsola düþüyor mu bakacaðýz
        Debug.Log($"[GÖREV] {gameObject.name} objesiyle etkileþime girildi. Görev yöneticisine bildiriliyor: {esyaTipi}");

        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.EsyaTopla(esyaTipi);
        }
        else
        {
            Debug.LogError("[GÖREV HATASI] Sahne içinde QuestManager bulunamadý veya Instance atanmadý!");
        }
    }
}