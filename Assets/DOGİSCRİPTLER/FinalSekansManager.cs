using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // YENÝ: Sahne yönetimi için þart

public class FinalSekansManager : MonoBehaviour
{
    [Header("Final Objeleri")]
    public GameObject doktorObjesi;
    public Transform doktorSpawnNoktasi;
    public float doktorGövdeAçýAyarý = 90f; // Doktorun animasyon kaymasýný düzeltecek açý (90, -90 veya 270 dene)

    [Header("Sesler")]
    public AudioSource telsizSesi;
    public float telsizSuresi = 4.0f;
    public AudioClip silahPatlamaSesi;

    [Header("Animasyon ve Kamera")]
    public Transform oyuncuKamerasi;
    public Animator doktorAnimator;
    public float donusHizi = 2.0f;

    // =========================================================================
    // --- YENÝ: FÝNAL KARARTMA VE ANA MENÜ AYARLARI ---
    // =========================================================================
    [Header("Kapanis ve Ana Menu Ayarlari")]
    public CanvasGroup finalFadeGroup; // Kararacak olan o siyah ekran (Sorgudaki veya Introdaki CanvasGroup'u atayabilirsin)
    public float ekranKararmaSuresi = 3.0f; // Ekranýn yavaþ yavaþ kararma süresi
    public float anaMenuBeklemeSuresi = 7.5f; // Siyah ekranda kaç saniye bekleyecek? (7-8 saniye)
    public string anaMenuSahneAdi = "MainMenuScene"; // Unity'deki Ana Menü sahnenin tam adý nedir?
    // =========================================================================

    private bool alandaMi = false;
    private bool sekansBasladiMi = false;
    private GameObject oyuncu;

    private void Awake()
    {
        // Oyun baþlarken final fade ekranýnýn kapalý olduðundan emin oluyoruz
        if (finalFadeGroup != null)
        {
            finalFadeGroup.alpha = 0f;
            finalFadeGroup.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) alandaMi = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) alandaMi = false;
    }

    private void Update()
    {
        if (alandaMi && !sekansBasladiMi && Input.GetKeyDown(KeyCode.E))
        {
            sekansBasladiMi = true;
            oyuncu = GameObject.FindGameObjectWithTag("Player");
            StartCoroutine(FinalSinematigiBaslat());
        }
    }

    private IEnumerator FinalSinematigiBaslat()
    {
        Debug.Log("FÝNAL: Sinematik Baþladý!");

        // 1. KÝLÝT 
        KarakteriKilitle(oyuncu, true);

        // CÝNEMACHÝNE KÝLÝDÝNÝ KIRMA
        if (oyuncuKamerasi != null)
        {
            Behaviour brain = oyuncuKamerasi.GetComponent("CinemachineBrain") as Behaviour;
            if (brain != null) brain.enabled = false;
        }

        // 2. TELSÝZ
        if (telsizSesi != null) telsizSesi.Play();
        yield return new WaitForSeconds(telsizSuresi);

        // 3. DOKTOR SPAWN
        if (doktorObjesi != null && doktorSpawnNoktasi != null)
        {
            doktorObjesi.transform.position = doktorSpawnNoktasi.position;

            // Önce oyuncuya düz bakmasýný saðlýyoruz
            doktorObjesi.transform.LookAt(new Vector3(oyuncu.transform.position.x, doktorObjesi.transform.position.y, oyuncu.transform.position.z));

            // HÝLE: Animasyon soluna doðru ateþ ettiði için doktoru kendi etrafýnda döndürüp açýyý eþitliyoruz!
            doktorObjesi.transform.Rotate(0, doktorGövdeAçýAyarý, 0);

            doktorObjesi.SetActive(true);
            Debug.Log("FÝNAL: Doktor açýsý düzeltilerek arkada spawn oldu.");
        }

        // 4. OYUNCU ARKASINA DÖNER
        yield return StartCoroutine(YavascaDoktoraDon());

        // 5. DOKTOR ATEÞ EDER
        if (doktorAnimator != null)
        {
            doktorAnimator.SetTrigger("AtesEt");
            yield return new WaitForSeconds(1.2f); // Silahý doðrultma payý
        }

        // Silah patlama sesi
        if (silahPatlamaSesi != null)
        {
            AudioSource.PlayClipAtPoint(silahPatlamaSesi, oyuncuKamerasi.position);
        }

        // 6. OYUNCU YERE YIÐILIR
        yield return StartCoroutine(YereYigil());

        // =========================================================================
        // --- YENÝ SENEKANS: YAVAÞÇA FADE OUT VE ANA MENÜYE DÖNÜÞ ---
        // =========================================================================

        // Karakter yere düþtükten sonra 1.5 saniye yerde acý içinde bekler (Dramatik Etki)
        yield return new WaitForSeconds(1.5f);

        // Ekran yavaþ yavaþ kararmaya baþlar
        Debug.Log("FÝNAL: Ekran yavaþça kararýyor...");
        yield return StartCoroutine(FinalEkraniniKarart(1f));

        // Ekran tamamen siyah olduktan sonra 7-8 saniye boyunca bekler (Yapýmcý kadrosu akýyor gibi düþün)
        Debug.Log($"FÝNAL: Siyah ekranda {anaMenuBeklemeSuresi} saniye bekleniyor...");
        yield return new WaitForSeconds(anaMenuBeklemeSuresi);

        // Ve muazzam son... Ana menü sahnesi yüklenir!
        Debug.Log("FÝNAL: Ana menüye dönülüyor. Tebrikler kanka, oyun bitti!");
        SceneManager.LoadScene("MainMenuScene");
    }

    private IEnumerator YavascaDoktoraDon()
    {
        if (oyuncuKamerasi == null || doktorObjesi == null) yield break;

        Quaternion baslangicRotasyonu = oyuncuKamerasi.rotation;
        Vector3 hedefYon = (doktorObjesi.transform.position + new Vector3(0, 1.5f, 0)) - oyuncuKamerasi.position;
        Quaternion hedefRotasyon = Quaternion.LookRotation(hedefYon);

        float gecenSure = 0f;
        while (gecenSure < donusHizi)
        {
            gecenSure += Time.deltaTime;
            oyuncuKamerasi.rotation = Quaternion.Slerp(baslangicRotasyonu, hedefRotasyon, gecenSure / donusHizi);
            yield return null;
        }
        oyuncuKamerasi.rotation = hedefRotasyon;
    }

    private IEnumerator YereYigil()
    {
        if (oyuncuKamerasi == null) yield break;

        Vector3 baslangicPozisyonu = oyuncuKamerasi.localPosition;
        Quaternion baslangicRotasyonu = oyuncuKamerasi.localRotation;

        Vector3 hedefPozisyon = baslangicPozisyonu - new Vector3(0, 1.4f, 0);
        Quaternion hedefRotasyon = baslangicRotasyonu * Quaternion.Euler(10f, 0, 80f);

        float dususSuresi = 0.8f;
        float gecenSure = 0f;

        while (gecenSure < dususSuresi)
        {
            gecenSure += Time.deltaTime;
            oyuncuKamerasi.localPosition = Vector3.Lerp(baslangicPozisyonu, hedefPozisyon, gecenSure / dususSuresi);
            oyuncuKamerasi.localRotation = Quaternion.Slerp(baslangicRotasyonu, hedefRotasyon, gecenSure / dususSuresi);
            yield return null;
        }
    }

    // Kapanýþa özel yavaþ karartma motoru
    private IEnumerator FinalEkraniniKarart(float hedefAlpha)
    {
        if (finalFadeGroup == null) yield break;

        finalFadeGroup.transform.SetAsLastSibling(); // En öne zorla
        finalFadeGroup.gameObject.SetActive(true);

        float baslangicAlpha = finalFadeGroup.alpha;
        float gecenSure = 0f;

        while (gecenSure < ekranKararmaSuresi)
        {
            gecenSure += Time.unscaledDeltaTime;
            finalFadeGroup.alpha = Mathf.Lerp(baslangicAlpha, hedefAlpha, gecenSure / ekranKararmaSuresi);
            yield return null;
        }
        finalFadeGroup.alpha = hedefAlpha;
    }

    private void KarakteriKilitle(GameObject oyuncuObj, bool kilitliMi)
    {
        Cursor.lockState = kilitliMi ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = kilitliMi;

        MonoBehaviour[] tumScriptler = oyuncuObj.GetComponents<MonoBehaviour>();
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
}