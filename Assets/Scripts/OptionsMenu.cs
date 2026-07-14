using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using TMPro; // YENÝ: Dropdown (TextMeshPro) için þart
using System.Collections.Generic; // YENÝ: Listeler için þart

public class OptionsMenu : MonoBehaviour
{
    [Header("UI Bilesenleri")]
    public Slider brightnessSlider;
    public Slider volumeSlider;
    public TMP_Dropdown resolutionDropdown; // Çözünürlük menüsü
    public Toggle fullscreenToggle; // Tam ekran tiki

    [Header("Grafik Ayarlari")]
    public Volume globalVolume;

    private ColorAdjustments colorAdjustments;
    private Resolution[] ekranCozunurlukleri; // Bilgisayarýn desteklediði çözünürlükleri tutacak liste

    void Start()
    {
        // --- 1. PARLAKLIK KURULUMU ---
        if (globalVolume != null && globalVolume.profile != null)
        {
            if (!globalVolume.profile.TryGet(out colorAdjustments))
            {
                colorAdjustments = globalVolume.profile.Add<ColorAdjustments>(false);
            }
        }

        float kaydedilenParlaklik = PlayerPrefs.GetFloat("OyunParlakligi", 0f);
        if (brightnessSlider != null)
        {
            brightnessSlider.onValueChanged.RemoveAllListeners();
            brightnessSlider.value = kaydedilenParlaklik;
            brightnessSlider.onValueChanged.AddListener(ChangeBrightness);
        }
        ApplyBrightness(kaydedilenParlaklik);

        // --- 2. SES KURULUMU ---
        float kaydedilenSes = PlayerPrefs.GetFloat("OyunSesi", 1f);
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveAllListeners();
            volumeSlider.value = kaydedilenSes;
            volumeSlider.onValueChanged.AddListener(ChangeVolume);
        }
        ApplyVolume(kaydedilenSes);

        // --- 3. ÇÖZÜNÜRLÜK (RESOLUTION) KURULUMU ---
        if (resolutionDropdown != null)
        {
            ekranCozunurlukleri = Screen.resolutions; // Bilgisayarýn tüm çözünürlüklerini al
            resolutionDropdown.ClearOptions(); // Ýçindeki eski/varsayýlan yazýlarý temizle

            List<string> secenekler = new List<string>();
            int guncelCozunurlukIndex = 0;

            for (int i = 0; i < ekranCozunurlukleri.Length; i++)
            {
                // Çözünürlükleri "1920 x 1080" formatýnda metne çevir
                string secenek = ekranCozunurlukleri[i].width + " x " + ekranCozunurlukleri[i].height;
                secenekler.Add(secenek);

                // Eðer döngüdeki çözünürlük, ekranýn þu anki çözünürlüðüyle aynýysa indexini kaydet
                if (ekranCozunurlukleri[i].width == Screen.currentResolution.width &&
                    ekranCozunurlukleri[i].height == Screen.currentResolution.height)
                {
                    guncelCozunurlukIndex = i;
                }
            }

            resolutionDropdown.AddOptions(secenekler); // Listeyi menüye ekle

            // Kayýtlý çözünürlük var mý bak, yoksa mevcut ekran çözünürlüðünü seç
            int kaydedilenCozunurluk = PlayerPrefs.GetInt("Cozunurluk", guncelCozunurlukIndex);
            resolutionDropdown.value = kaydedilenCozunurluk;
            resolutionDropdown.RefreshShownValue();

            // Deðer deðiþtiðinde fonksiyonu tetikle
            resolutionDropdown.onValueChanged.AddListener(CozunurlukAyarla);
        }

        // --- 4. TAM EKRAN (FULLSCREEN) KURULUMU ---
        if (fullscreenToggle != null)
        {
            // Kayýtlý tam ekran ayarýný çek (1 = Açýk, 0 = Kapalý)
            bool tamEkranMi = PlayerPrefs.GetInt("TamEkran", 1) == 1;

            fullscreenToggle.isOn = tamEkranMi;
            fullscreenToggle.onValueChanged.AddListener(TamEkranAyarla);

            // Baþlangýçta bu ayarý uygula
            TamEkranAyarla(tamEkranMi);
        }
    }

    // ==========================================
    // --- ÇÖZÜNÜRLÜK VE TAM EKRAN MOTORLARI ---
    // ==========================================

    public void CozunurlukAyarla(int cozunurlukIndex)
    {
        Resolution secilenCozunurluk = ekranCozunurlukleri[cozunurlukIndex];

        // Yeni çözünürlüðü uygula (Tam ekran modunu bozmadan)
        Screen.SetResolution(secilenCozunurluk.width, secilenCozunurluk.height, Screen.fullScreenMode);

        PlayerPrefs.SetInt("Cozunurluk", cozunurlukIndex);
        PlayerPrefs.Save();
    }

    public void TamEkranAyarla(bool tamEkranMi)
    {
        if (tamEkranMi)
        {
            // Toggle TÝKLÝ ise -> Bildiðimiz "Exclusive" Tam Ekran
            Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
        }
        else
        {
            // Toggle KAPALI ise -> Ýstediðin gibi Penceresiz Tam Ekran (Borderless)
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }

        PlayerPrefs.SetInt("TamEkran", tamEkranMi ? 1 : 0);
        PlayerPrefs.Save();
    }

    // ==========================================
    // --- PARLAKLIK VE SES MOTORLARI ---
    // ==========================================

    public void ChangeBrightness(float deger)
    {
        ApplyBrightness(deger);
        PlayerPrefs.SetFloat("OyunParlakligi", deger);
        PlayerPrefs.Save();
    }

    public void ApplyBrightness(float deger)
    {
        if (colorAdjustments != null)
        {
            colorAdjustments.postExposure.overrideState = true;
            colorAdjustments.postExposure.value = deger;
        }
    }

    public void ChangeVolume(float deger)
    {
        ApplyVolume(deger);
        PlayerPrefs.SetFloat("OyunSesi", deger);
        PlayerPrefs.Save();
    }

    public void ApplyVolume(float deger)
    {
        AudioListener.volume = deger;
    }
}