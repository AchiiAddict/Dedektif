using UnityEngine;

public class CinayetMahaliTrigger : MonoBehaviour
{
    private MeshRenderer gorevAlaniGorseli;

    private void Awake()
    {
        // Kendi objemiz uzerindeki Mesh Renderer'i buluyoruz
        gorevAlaniGorseli = GetComponent<MeshRenderer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // QuestManager'a ulastigimizi bildiriyoruz
            if (QuestManager.Instance != null)
            {
                QuestManager.Instance.CinayetMahalineUlasildi();
            }

            // Gorsel efekti (sari parlamayi) kapatiyoruz
            if (gorevAlaniGorseli != null)
            {
                gorevAlaniGorseli.enabled = false;
            }

            // Trigger alanini kapatiyoruz ki tekrar tetiklenmesin
            // Artik gorev gorselini kapattigimiz icin, objeyi tamamen kapatmak yerine 
            // sadece collider'i kapatmak daha temiz olabilir (veya gorev bitince objeyi silebiliriz).
            GetComponent<BoxCollider>().enabled = false;
        }
    }
}