using UnityEngine;

public class NPCInteraction : EtkilesebilirObje
{
    [SerializeField] private NPCController npcController;

    private void Reset()
    {
        if (npcController == null)
            npcController = GetComponentInParent<NPCController>();
    }

    private void Awake()
    {
        if (npcController == null)
            npcController = GetComponentInParent<NPCController>();
    }

    public override void Etkilesim()
    {
        if (npcController == null)
        {
            Debug.LogWarning($"{gameObject.name} üzerinde NPCController bulunamadı.");
            return;
        }

        npcController.KonusmayiBaslat();
        foreach (GameObject obj in UnityEngine.Object.FindObjectsByType<GameObject>(UnityEngine.FindObjectsSortMode.None))
        {
            if (obj.GetComponent("SorguSistemi") != null)
            {
                obj.SendMessage("SetAktifNPC", gameObject, UnityEngine.SendMessageOptions.DontRequireReceiver);
                break;
            }
        }
        // Gelen Object türünü (Component) yazarak açıkça dönüştürüyoruz
        // Sahnedeki tüm objelere "Sen QuestManager mısın?" diye soruyoruz
        foreach (GameObject obj in GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (obj.GetComponent("QuestManager") != null)
            {
                obj.SendMessage("NPCIleKonusuldu", SendMessageOptions.DontRequireReceiver);
                break; // Bulduğumuz an döngüden çıkıyoruz
            }
        }
    }

    public override string EtkilesimMetniGetir()
    {
        if (npcController == null)
            return "Etkileşim";

        if (!npcController.KonusabilirMi)
            return string.Empty;

        return "Konuş";
    }
}