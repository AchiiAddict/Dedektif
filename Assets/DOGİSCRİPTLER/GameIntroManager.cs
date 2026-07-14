using System.Collections;
using UnityEngine;
using Unity.Cinemachine; // Unity 6 Cinemachine kütüphanesi

public class GameIntroManager : MonoBehaviour
{
    [Header("UI Ayarlarý")]
    public CanvasGroup fadeImageGroup;
    public float fadeSuresi = 2f;

    [Header("FPS Kamera ve Hedef")]
    public Transform oyuncuKamerasi; // Inspector'dan MAIN CAMERA'yý (Karakterin içindeki) sürükle
    public Transform telsiz;
    public float donmeSuresi = 2f;

    [Header("Oyuncu Kontrolleri")]
    public MonoBehaviour fareKontrolScripti;
    public MonoBehaviour hareketScripti;

    [Header("Ses")]
    public AudioSource telsizSesi;

    private void Start()
    {
        StartCoroutine(IntroSekansiniBaslat());
    }

    private IEnumerator IntroSekansiniBaslat()
    {
        // 1. OYUNCUYU KÝTLE VE KAMERAYI SERBEST BIRAK
        if (fareKontrolScripti != null) fareKontrolScripti.enabled = false;
        if (hareketScripti != null) hareketScripti.enabled = false;

        // EÐER kamerada CinemachineBrain varsa, kodu engellememesi için geçici olarak kapatýyoruz
        CinemachineBrain brain = oyuncuKamerasi.GetComponent<CinemachineBrain>();
        if (brain != null) brain.enabled = false;

        // 2. Siyah Ekraný Aydýnlat
        float sayac = 0f;
        while (sayac < fadeSuresi)
        {
            sayac += Time.deltaTime;
            fadeImageGroup.alpha = Mathf.Lerp(1f, 0f, sayac / fadeSuresi);
            yield return null;
        }
        fadeImageGroup.alpha = 0f;

        yield return new WaitForSeconds(1f);

        // 3. KAMERAYI TELSÝZE ÇEVÝR (Slerp ile yumuþak dönüþ)
        sayac = 0f;
        Quaternion baslangicAcisi = oyuncuKamerasi.rotation;

        // Telsizin merkezine bakmasý için yönü hesapla
        Vector3 telsizeDogru = (telsiz.position - oyuncuKamerasi.position).normalized;
        Quaternion hedefAci = Quaternion.LookRotation(telsizeDogru);

        while (sayac < donmeSuresi)
        {
            sayac += Time.deltaTime;
            // Dönüþü uygula
            oyuncuKamerasi.rotation = Quaternion.Slerp(baslangicAcisi, hedefAci, sayac / donmeSuresi);
            yield return null;
        }

        // Dönüþün tam telsizde bittiðinden emin ol
        oyuncuKamerasi.rotation = hedefAci;

        // 4. Ses Çal ve Bekle
        if (telsizSesi != null)
        {
            telsizSesi.Play();
            yield return new WaitForSeconds(telsizSesi.clip.length);
        }

        // 5. KONTROLLERÝ VE SÝSTEMLERÝ GERÝ VER
        if (brain != null) brain.enabled = true;
        if (fareKontrolScripti != null) fareKontrolScripti.enabled = true;
        if (hareketScripti != null) hareketScripti.enabled = true;

        IlkGorevleriBaslat();
    }

    private void IlkGorevleriBaslat()
    {
        Debug.Log("Intro bitti! Þimdi Kulak çöpü görevlerine geçebiliriz.");
    }
}