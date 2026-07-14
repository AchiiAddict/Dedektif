using UnityEngine;

public class OyunMuzikManager : MonoBehaviour
{
    public static OyunMuzikManager Instance;

    [Header("Müzik Ayarý")]
    public AudioClip oyunArkaPlanMuzigi;

    [Range(0f, 1f)]
    public float varsayilanMuzikSesi = 0.3f; // YENÝ: Inspector'dan müziði kýsmak için!

    private AudioSource audioSource;
    private bool muzikDuraklatildiMi = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void Start()
    {
        if (oyunArkaPlanMuzigi != null)
        {
            audioSource.clip = oyunArkaPlanMuzigi;
            audioSource.loop = true;
            audioSource.playOnAwake = false;

            // Menüde bir ayar yapýldýysa onu çeker, yapýlmadýysa senin ayarladýðýn varsayýlan sesi kullanýr
            audioSource.volume = PlayerPrefs.GetFloat("MuzikSesi", varsayilanMuzikSesi);

            audioSource.Play();
        }
    }

    private void Update()
    {
    }

    // YENÝ: Menüden kaydýrma çubuðuyla anýnda sesi deðiþtirmek için
    public void SesiAnindaDegistir(float yeniSes)
    {
        if (audioSource != null)
        {
            audioSource.volume = yeniSes;
        }
    }
}