using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class MenuController : MonoBehaviour
{
    [Header("UI Panelleri")]
    public GameObject startTextPanel;
    public GameObject mainMenuPanel;
    public CanvasGroup startTextCanvasGroup; // YENÝ: Saydamlýk (Fade) kontrolü için

    [Header("Kameralar ve Hedefler")]
    public Transform mainCamera;
    public Transform menuPoint;
    public float transitionSpeed = 2.0f;

    private bool isTransitioning = false;
    private bool menuOpened = false;
    private bool canReceiveInput = false; // YENÝ: Yazý belirene kadar tuþlarý kitlemek için

    void Start()
    {
        // Panellerin baþlangýç durumu
        startTextPanel.SetActive(true);
        mainMenuPanel.SetActive(false);

        // Baþlangýçta yazýyý anýnda tamamen görünmez yap
        if (startTextCanvasGroup != null)
            startTextCanvasGroup.alpha = 0f;

        // Oyun açýlýþ animasyonunu (bekleme + belirme) baþlat
        StartCoroutine(IntroSequence());
    }

    void Update()
    {
        // Sadece canReceiveInput true ise (yazý tamamen belirdiyse) tuþlarý dinle
        if (canReceiveInput && !isTransitioning && !menuOpened)
        {
            bool anyKeyPressed = false;

            if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
                anyKeyPressed = true;

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                anyKeyPressed = true;

            // Tuþa basýldýðýnda çýkýþ ve geçiþ animasyonunu baþlat
            if (anyKeyPressed)
            {
                StartCoroutine(OutroSequenceAndMoveCamera());
            }
        }

        // Kamera Geçiþi (Sadece Outro bittikten sonra çalýþacak)
        if (isTransitioning && mainCamera != null)
        {
            mainCamera.position = Vector3.Lerp(mainCamera.position, menuPoint.position, Time.deltaTime * transitionSpeed);
            mainCamera.rotation = Quaternion.Slerp(mainCamera.rotation, menuPoint.rotation, Time.deltaTime * transitionSpeed);

            if (Vector3.Distance(mainCamera.position, menuPoint.position) < 0.001f)
            {
                isTransitioning = false;
                menuOpened = true;
                mainMenuPanel.SetActive(true);
            }
        }
    }

    // --- AÇILIÞ SEKANSI ---
    IEnumerator IntroSequence()
    {
        // 1. Oyun açýldýðýnda 2 saniye hiçbir þey yapmadan bekle
        yield return new WaitForSeconds(2.0f);

        // 2. 2 saniye boyunca yavaþça belir (Fade In)
        float elapsedTime = 0f;
        float fadeDuration = 2.0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            startTextCanvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
            yield return null;
        }

        // Tam görünür olduðundan emin ol
        startTextCanvasGroup.alpha = 1f;

        // 3. Yazý tamamen belirdi, artýk oyuncu tuþlara basabilir
        canReceiveInput = true;
    }

    // --- ÇIKIÞ VE GEÇÝÞ SEKANSI ---
    IEnumerator OutroSequenceAndMoveCamera()
    {
        // 1. Oyuncu bir kere tuþa bastý, spamlamasýný engellemek için giriþi tekrar kapat
        canReceiveInput = false;

        // 2. 1 saniye boyunca yavaþça kaybol (Fade Out)
        float elapsedTime = 0f;
        float fadeDuration = 1.0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            startTextCanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            yield return null;
        }

        // Tamamen görünmez olduðundan emin ol ve paneli kapat
        startTextCanvasGroup.alpha = 0f;
        startTextPanel.SetActive(false);

        // 3. Yazý kaybolma iþlemi BÝTTÝ, artýk kamerayý menüye doðru hareket ettirebiliriz
        isTransitioning = true;
    }
}