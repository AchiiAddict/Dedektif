using UnityEngine;
using UnityEngine.Events;

public class ArabaEtkilesim : EtkilesebilirObje
{
    [Header("Araba Etkileþim Ayarlarý")]
    [SerializeField] private UnityEvent arabaEtkilesimEventi;

    public override void Etkilesim()
    {
        Debug.Log("Araba ile etkileþime girildi: " + gameObject.name);

        if (arabaEtkilesimEventi == null)
        {
            Debug.LogWarning("Araba etkileþim eventi boþ: " + gameObject.name);
            return;
        }

        arabaEtkilesimEventi.Invoke();
    }
}