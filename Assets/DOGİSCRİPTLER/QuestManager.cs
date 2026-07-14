using UnityEngine;
using TMPro;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    [Header("Karakol Gecis Ayari")]
    public GameObject karakolTriggerObjesi;

    [Header("UI Ayarlari")]
    public TextMeshProUGUI gorevText;

    [Header("Gorev 1 Durumu (Intro Sonrasi)")]
    public int toplananKulakCopu = 0;
    public bool kameraAlindi = false;
    public bool kagitAlindi = false;

    [Header("Navigasyon Gecis Durumu")]
    public bool cinayetMahalineGidildi = false;

    [Header("Gorev 2 (Olay Yeri) Durumu")]
    public int toplananKanit = 0;
    public bool kanliBicakBulundu = false;
    public int konusulanKisiSayisi = 0;

    [Header("Sorgu Final Ayarlari")]
    public int sorgulananKisiSayisi = 0;

    // --- YENÝ: FÝNALE ÖZEL FABRÝKA SPAWN AYARI ---
    [Header("Final (Fabrika) Ayarlari")]
    public GameObject fabrikaAdamiObjesi;
    public GameObject DOKTORKAYBOLSUN;
    public GameObject görünmezKüp;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    // YENÝ: Obje aktifleþtiðinde gökyüzünü dinlemeye baþla
    private void OnEnable()
    {
        EvidenceManager.OnDNAToplandi += DNAKanitiGeldi;
    }

    // YENÝ: Obje kapanýrsa dinlemeyi býrak (Hata vermemesi için þart)
    private void OnDisable()
    {
        EvidenceManager.OnDNAToplandi -= DNAKanitiGeldi;
    }

    private void Start()
    {
        DOKTORKAYBOLSUN.SetActive(true);
        ArayuzuGuncelle();
    }

    // YENÝ: Fiþek patladýðýnda çalýþacak olan asýl kod!
    private void DNAKanitiGeldi()
    {
        toplananKanit++;
        ArayuzuGuncelle();
        GorevTamamlandiMiKontrolEt();
        Debug.Log("[QuestManager]: EvidenceManager'dan sinyal alýndý, görev ilerletildi!");
    }

    public void EsyaTopla(string esyaTipi)
    {
        if (esyaTipi == "KulakCopu") toplananKulakCopu++;
        else if (esyaTipi == "Kamera") kameraAlindi = true;
        else if (esyaTipi == "Kagit") kagitAlindi = true;
        else if (esyaTipi == "Kanit") toplananKanit++;
        else if (esyaTipi == "KanliBicak") kanliBicakBulundu = true;

        ArayuzuGuncelle();
        GorevTamamlandiMiKontrolEt();
    }

    public void NPCIleKonusuldu()
    {
        if (cinayetMahalineGidildi && konusulanKisiSayisi < 2)
        {
            konusulanKisiSayisi++;
            ArayuzuGuncelle();
            GorevTamamlandiMiKontrolEt();
        }
    }

    public void CinayetMahalineUlasildi()
    {
        cinayetMahalineGidildi = true;
        ArayuzuGuncelle();
        Debug.Log("Cinayet mahaline basariyla girildi. Olay yeri inceleme gorevleri aktif.");
    }

    private void ArayuzuGuncelle()
    {
        if (gorevText == null) return;

        string yazi = "GOREVLER:\n";

        if (!cinayetMahalineGidildi)
        {
            yazi += $"- Kulak Copleri ({toplananKulakCopu}/3)\n";
            yazi += kameraAlindi ? "- Fotograf Makinesi (Alindi)\n" : "- Fotograf Makinesi\n";
            yazi += kagitAlindi ? "- Bos Fotograf Kagidi (Alindi)\n" : "- Bos Fotograf Kagidi\n";

            if (toplananKulakCopu >= 3 && kameraAlindi && kagitAlindi)
            {
                yazi = "YENI GOREV:\n- Olay Yerine (Sari Parlayan Alana) Git!";
                gorevText.color = Color.yellow;
            }
        }
        else
        {
            gorevText.color = Color.white;
            yazi += $"- DNA Orneklerini Bul ve Topla. (Kulak Copu ile R Bas) ({toplananKanit}/3)\n";
            yazi += kanliBicakBulundu ? "- Delili Bul(En Son Al) [Kanli Bicak] (Bulundu)\n" : "- Delili Bul [Kanli Bicak]\n";
            yazi += $"- Olay Yerindeki Polisle Konus ({konusulanKisiSayisi}/2)\n";
        }

        gorevText.text = yazi;
    }

    private void GorevTamamlandiMiKontrolEt()
    {
        if (cinayetMahalineGidildi && toplananKanit >= 3 && kanliBicakBulundu && konusulanKisiSayisi >= 2)
        {
            gorevText.color = Color.green;
            gorevText.text = "YENI GOREV:\n- Karakola Don ve Herkesi Sorgula!";

            if (karakolTriggerObjesi != null)
            {
                karakolTriggerObjesi.SetActive(true);
            }
        }
    }

    public void KarakolaGirildiGorevGuncelle()
    {
        if (gorevText != null)
        {
            fabrikaAdamiObjesi.SetActive(false);
            gorevText.color = Color.white;
            gorevText.text = "GOREV:\n- Yukari Kata Cik ve 3 Supheliyi Sorgula!";
        }
    }

    // --- SORGULAR BÝTTÝÐÝNDE TETÝKLENEN FÝNAL MOTORU ---
    public void SorguTamamlandi()
    {
        sorgulananKisiSayisi++;
        Debug.Log($"Sorgulanan kiþi sayýsý: {sorgulananKisiSayisi}/3");

        if (sorgulananKisiSayisi >= 3)
        {
            // === FÝNAL TETÝKLENDÝ: 3 ADAM DA SÝLÝNDÝ ===

            // 1. Fabrika çevresinde görünmez/kapalý duran o asýl adamý spawn (aktif) ediyoruz
            if (fabrikaAdamiObjesi != null)
            {
                görünmezKüp.SetActive(true);
                fabrikaAdamiObjesi.SetActive(true);
                Debug.Log("FÝNAL: Fabrika cevresindeki gizemli adam basariyla spawn edildi!");
            }

            // 2. Arayüz görev yazýsýný kýrmýzý/dikkat çekici yapýp finale yönlendiriyoruz
            if (gorevText != null)
            {
                gorevText.color = new Color(1f, 0.3f, 0.3f); // Dikkat çekici açýk kýrmýzý
                gorevText.text = "FÝNAL GÖREVÝ: (Ýpucu : Bilgisayardan DNA orneklerini inceleyebilirsin.)\n- KATÝL KÝM?";
            }
        }
        else
        {
            // Hala sorgulanacak adam varsa sayýyý ekranda güncel tut
            if (gorevText != null)
            {
                gorevText.color = Color.white;
                gorevText.text = $"GOREV:\n- Suphelileri Sorgula! ({sorgulananKisiSayisi}/3)";
            }
        }
    }
}