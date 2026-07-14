using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI; // YENÝ: Buton bileþenini okuyabilmek için eklendi

public class TextColorOnHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Gerekli Bileþenler")]
    [Tooltip("Rengi deðiþecek olan TextMeshProUGUI objesini buraya sürükleyin.")]
    public TextMeshProUGUI buttonText;

    [Tooltip("Eðer bu script butonun kendi üzerindeyse boþ býrakabilirsiniz, otomatik bulur.")]
    public Button butonBileseni; // YENÝ: Butonun aktif/pasif durumunu kontrol etmek için

    [Header("Renk Ayarlarý")]
    public Color normalColor = Color.white;
    public Color hoverColor = Color.yellow;
    public Color disabledColor = Color.gray; // YENÝ: Buton deaktif olduðunda alacaðý renk (Inspector'dan ayarlanýr)

    private bool isMouseOver = false;

    private void Start()
    {
        // Eðer buton bileþeni Inspector'dan atanmamýþsa, üzerinde bulunduðu objeden otomatik çek
        if (butonBileseni == null)
        {
            butonBileseni = GetComponent<Button>();
        }

        if (buttonText == null)
        {
            Debug.LogWarning("TextColorOnHover: buttonText atanmamýþ!", this);
        }

        DurumaGoreRengiAyarla();
    }

    private void Update()
    {
        // Buton sonradan kodla deaktif edilirse anýnda fark edip rengi güncellemesi için
        DurumaGoreRengiAyarla();
    }

    // YENÝ: Rengi tek bir merkezden ve butonun durumuna göre karar veren motor
    private void DurumaGoreRengiAyarla()
    {
        if (buttonText == null || butonBileseni == null) return;

        if (!butonBileseni.interactable)
        {
            // Eðer buton kapalýysa, fare üstünde olsa bile deaktif rengi ezerek bas!
            buttonText.color = disabledColor;
        }
        else
        {
            // Buton açýksa, farenin üstünde olup olmamasýna göre davran
            buttonText.color = isMouseOver ? hoverColor : normalColor;
        }
    }

    // Fare imleci butonun üzerine geldiðinde çalýþýr
    public void OnPointerEnter(PointerEventData eventData)
    {
        isMouseOver = true;
        DurumaGoreRengiAyarla();
    }

    // Fare imleci butonun üzerinden ayrýldýðýnda çalýþýr
    public void OnPointerExit(PointerEventData eventData)
    {
        isMouseOver = false;
        DurumaGoreRengiAyarla();
    }
}