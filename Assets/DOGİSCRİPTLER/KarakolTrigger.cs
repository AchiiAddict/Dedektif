using UnityEngine;

public class KarakolTrigger : MonoBehaviour
{
    [Header("Sorgu Ayarlari")]
    public GameObject suphelilerGrubu; // Sahnede yukarýda bekleyen 3 adamýn ortak üst objesi

    [Header("Olay Yeri Temizligi")]
    public GameObject doktorObjesi; // Sahnede cinayet mahallinde duran Doctor_Male_B objesi

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. Doktor adamý sahneden gizliyoruz (Karakola dönüldü)
            if (doktorObjesi != null)
            {
                doktorObjesi.SetActive(false);
                Debug.Log("Doktor olay yerinden ayrildi, sahneden gizlendi.");
            }

            // 2. Yukarýdaki 3 þüpheliyi sahnede görünür yapýyoruz
            if (suphelilerGrubu != null)
            {
                suphelilerGrubu.SetActive(true);
                Debug.Log("Þüpheliler yukarýda spawn edildi.");
            }

            // 3. QuestManager'a görev yazýsýný yeniletme mesajý yolluyoruz
            foreach (GameObject obj in GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (obj.GetComponent("QuestManager") != null)
                {
                    obj.SendMessage("KarakolaGirildiGorevGuncelle", SendMessageOptions.DontRequireReceiver);
                    break;
                }
            }

            // Trigger görevini yaptý, kendini tamamen imha ediyor
            gameObject.SetActive(false);
        }
    }
}