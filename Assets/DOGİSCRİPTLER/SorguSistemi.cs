using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SorguSistemi : MonoBehaviour
{
    public static SorguSistemi Instance;

    // Eski sistem için hafýza (Ýhtiyat olarak duruyor)
    public static GameObject aktifKonusulanAdam;

    // --- BURAYI CANVAS GROUP OLARAK DEÐÝÞTÝRDÝK ---
    [Header("UI Fade Ayarlari")]
    public CanvasGroup fadeGroup;
    public float fadeSuresi = 1.0f;

    [Header("Sorgu Odasi Noktalari")]
    public Transform oyuncuSorguOdaNoktasi;
    public Transform supheliSorguOdaNoktasi;

    [Header("Geri Donus Noktasi")]
    public Transform oyuncuGeriDonisNoktasi;

    private GameObject suAnkiAktifSupheli;

    private void Awake()
    {
        if (Instance == null) Instance = this;

        if (fadeGroup != null)
        {
            fadeGroup.alpha = 0f;
            fadeGroup.gameObject.SetActive(false);
        }
    }

    // --- SADECE SEN YUKARIDA ADAMA TIKLADIÐINDA ÇALIÞACAK KISIM ---
    public void SorguyuBaslat(GameObject oyuncu, GameObject supheli)
    {
        suAnkiAktifSupheli = supheli;
        StartCoroutine(SorguBaslatRoutine(oyuncu, supheli));
    }

    private IEnumerator SorguBaslatRoutine(GameObject oyuncu, GameObject supheli)
    {
        yield return StartCoroutine(FadeEkran(1f)); // Ekran kararýyor

        KarakteriKilitle(oyuncu, true); // Karakter hareketleri kapanýyor, fare imleci açýlýyor

        // Fizik motoru çakýþmasýn diye saliseliðine CC kapatýyoruz
        CharacterController cc = oyuncu.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // Karþýlýklý sorgu masasýna ýþýnlama
        oyuncu.transform.position = oyuncuSorguOdaNoktasi.position;
        oyuncu.transform.rotation = oyuncuSorguOdaNoktasi.rotation;

        supheli.transform.position = supheliSorguOdaNoktasi.position;
        supheli.transform.rotation = supheliSorguOdaNoktasi.rotation;

        if (cc != null) cc.enabled = true;

        yield return new WaitForSeconds(0.3f);
        yield return StartCoroutine(FadeEkran(0f)); // Ekran açýlýyor (Diyaloglarýn baþlar)
    }

    // --- DÝYALOG NODELARIN BÝTTÝÐÝNDE ÇAÐIRACAÐIN KISIM ---
    public void SorguyuBitir(GameObject oyuncu)
    {
        StartCoroutine(SorguBitirRoutine(oyuncu));
    }

    private IEnumerator SorguBitirRoutine(GameObject oyuncu)
    {
        yield return StartCoroutine(FadeEkran(1f)); // Ekran kararýyor

        CharacterController cc = oyuncu.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // Oyuncuyu sorgu odasýndan yukarýdaki adamlarýn olduðu koridora geri fýrlatýr
        oyuncu.transform.position = oyuncuGeriDonisNoktasi.position;
        oyuncu.transform.rotation = oyuncuGeriDonisNoktasi.rotation;

        if (cc != null) cc.enabled = true;

        KarakteriKilitle(oyuncu, false); // Karakter kilidi açýlýyor, fare kapanýyor

        // Sorguladýðýmýz adamý sahneden kalýcý olarak siliyoruz
        if (suAnkiAktifSupheli != null)
        {
            Destroy(suAnkiAktifSupheli);

            // --- QUEST MANAGER'A "ADAMI SORGULADIK" HABERÝ YOLLUYORUZ ---
            foreach (GameObject obj in UnityEngine.Object.FindObjectsByType<GameObject>(UnityEngine.FindObjectsSortMode.None))
            {
                if (obj.GetComponent("QuestManager") != null)
                {
                    obj.SendMessage("SorguTamamlandi", SendMessageOptions.DontRequireReceiver);
                    break;
                }
            }
        }

        yield return new WaitForSeconds(0.3f);
        yield return StartCoroutine(FadeEkran(0f)); // Ekran pürüzsüzce açýlýyor
    }

    // --- CANVAS GROUP'A GÖRE YENÝDEN YAZILMIÞ FADE SÝSTEMÝ ---
    private IEnumerator FadeEkran(float hedefAlpha)
    {
        if (fadeGroup == null) yield break;

        fadeGroup.transform.SetAsLastSibling(); // Envanterin falan arkasýnda kalmasýn diye en öne zorlar

        if (hedefAlpha > 0f) fadeGroup.gameObject.SetActive(true);

        float baslangicAlpha = fadeGroup.alpha;
        float gecenSure = 0f;

        while (gecenSure < fadeSuresi)
        {
            gecenSure += Time.unscaledDeltaTime; // Oyun dursa bile çalýþýr
            fadeGroup.alpha = Mathf.Lerp(baslangicAlpha, hedefAlpha, gecenSure / fadeSuresi);
            yield return null;
        }

        fadeGroup.alpha = hedefAlpha;

        if (hedefAlpha <= 0f) fadeGroup.gameObject.SetActive(false);
    }

    private void KarakteriKilitle(GameObject oyuncu, bool kilitliMi)
    {
        Cursor.lockState = kilitliMi ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = kilitliMi;

        MonoBehaviour[] tumScriptler = oyuncu.GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in tumScriptler)
        {
            if (script == null) continue;
            string scriptAdi = script.GetType().Name;

            if (scriptAdi == "FirstPersonController" || scriptAdi == "PlayerMovement" ||
                scriptAdi == "KarakterHareket" || scriptAdi == "MouseLook" || scriptAdi == "PlayerInput")
            {
                script.enabled = !kilitliMi;
            }
        }
    }

    // ====================================================================
    // --- PAKETLERDEN GELEN MESAJLARI YAKALAYAN KÖPRÜLER ---
    // ====================================================================

    public void SetAktifNPC(GameObject npc)
    {
        suAnkiAktifSupheli = npc;
    }

    public void SorguyuBaslatPaket()
    {
        GameObject oyuncu = GameObject.FindGameObjectWithTag("Player");
        if (suAnkiAktifSupheli != null)
        {
            SorguyuBaslat(oyuncu, suAnkiAktifSupheli);
        }
    }

    // YENÝ VE GARANTÝLÝ SÝSTEM
    public void SorguyuBaslatGarantili(GameObject gelenNPC)
    {
        GameObject oyuncu = GameObject.FindGameObjectWithTag("Player");

        if (gelenNPC != null)
        {
            suAnkiAktifSupheli = gelenNPC;
            SorguyuBaslat(oyuncu, gelenNPC);
        }
    }

    public void SorguyuBitirPaket()
    {
        GameObject oyuncu = GameObject.FindGameObjectWithTag("Player");
        SorguyuBitir(oyuncu);
    }
}