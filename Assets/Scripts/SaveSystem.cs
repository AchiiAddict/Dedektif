using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveSystem : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public string playerTag = "Player";

    [Header("Continue Yapinca Kapanacak Sinematik Objeleri")]
    public GameObject[] continueSirasindaKapanacakObjeler;

    [Header("Pozisyon Yukleme Ayari")]
    public float pozisyonYuklemeGecikmesi = 0.25f;

    private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    [Serializable]
    public class SaveData
    {
        public bool saveAlindi;

        public string sceneName;

        public float playerX;
        public float playerY;
        public float playerZ;

        public int toplananKulakCopu;
        public bool kameraAlindi;
        public bool kagitAlindi;

        public bool cinayetMahalineGidildi;

        public int toplananKanit;
        public bool kanliBicakBulundu;
        public int konusulanKisiSayisi;

        public int sorgulananKisiSayisi;
    }

    private void Awake()
    {
        // Continue ile gelindiyse sinematiði olabildiðince erken kapat.
        if (SaveExists())
        {
            SinematikObjeleriniKapat();
        }
    }

    private void Start()
    {
        if (SaveExists())
        {
            StartCoroutine(LoadGameRoutine());
        }
    }

    public void SaveGame()
    {
        FindPlayer();

        QuestManager qm = FindQuestManager();

        if (qm == null)
        {
            Debug.LogError("SAVE ALINAMADI: QuestManager bulunamadi.");
            return;
        }

        SaveData data = new SaveData();

        data.saveAlindi = true;
        data.sceneName = SceneManager.GetActiveScene().name;

        if (player != null)
        {
            data.playerX = player.position.x;
            data.playerY = player.position.y;
            data.playerZ = player.position.z;
        }

        data.toplananKulakCopu = qm.toplananKulakCopu;
        data.kameraAlindi = qm.kameraAlindi;
        data.kagitAlindi = qm.kagitAlindi;

        data.cinayetMahalineGidildi = qm.cinayetMahalineGidildi;

        data.toplananKanit = qm.toplananKanit;
        data.kanliBicakBulundu = qm.kanliBicakBulundu;
        data.konusulanKisiSayisi = qm.konusulanKisiSayisi;

        data.sorgulananKisiSayisi = qm.sorgulananKisiSayisi;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);

        Debug.Log("SAVE ALINDI:");
        Debug.Log(json);
    }

    private IEnumerator LoadGameRoutine()
    {
        string json = File.ReadAllText(SavePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        if (data == null || !data.saveAlindi)
        {
            Debug.LogWarning("Save dosyasi bos veya bozuk.");
            yield break;
        }

        string aktifSahne = SceneManager.GetActiveScene().name;

        if (!string.IsNullOrEmpty(data.sceneName) && data.sceneName != aktifSahne)
        {
            SceneManager.LoadScene(data.sceneName);
            yield break;
        }

        yield return new WaitForSeconds(pozisyonYuklemeGecikmesi);

        ApplyData(data);
    }

    private void ApplyData(SaveData data)
    {
        FindPlayer();

        QuestManager qm = FindQuestManager();

        if (qm == null)
        {
            Debug.LogError("LOAD YAPILAMADI: QuestManager bulunamadi.");
            return;
        }

        qm.toplananKulakCopu = data.toplananKulakCopu;
        qm.kameraAlindi = data.kameraAlindi;
        qm.kagitAlindi = data.kagitAlindi;

        qm.cinayetMahalineGidildi = data.cinayetMahalineGidildi;

        qm.toplananKanit = data.toplananKanit;
        qm.kanliBicakBulundu = data.kanliBicakBulundu;
        qm.konusulanKisiSayisi = data.konusulanKisiSayisi;

        qm.sorgulananKisiSayisi = data.sorgulananKisiSayisi;

        if (player != null)
        {
            StartCoroutine(ForcePlayerPosition(data));
        }

        RefreshQuestManager(qm);

        Debug.Log("SAVE YUKLENDI.");
    }

    private IEnumerator ForcePlayerPosition(SaveData data)
    {
        Vector3 savedPosition = new Vector3(data.playerX, data.playerY, data.playerZ);

        CharacterController cc = player.GetComponent<CharacterController>();
        Rigidbody rb = player.GetComponent<Rigidbody>();

        if (cc != null)
            cc.enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        for (int i = 0; i < 10; i++)
        {
            player.position = savedPosition;
            yield return null;
        }

        if (rb != null)
        {
            rb.isKinematic = false;
        }

        if (cc != null)
            cc.enabled = true;

        Debug.Log("Player pozisyonu yuklendi: " + savedPosition);
    }

    private QuestManager FindQuestManager()
    {
        QuestManager qm = QuestManager.Instance;

        if (qm == null)
        {
            qm = FindObjectOfType<QuestManager>(true);
        }

        return qm;
    }

    private void FindPlayer()
    {
        if (player != null)
            return;

        GameObject foundPlayer = GameObject.FindGameObjectWithTag(playerTag);

        if (foundPlayer != null)
        {
            player = foundPlayer.transform;
        }
    }

    private void RefreshQuestManager(QuestManager qm)
    {
        InvokePrivateMethod(qm, "ArayuzuGuncelle");
        InvokePrivateMethod(qm, "GorevTamamlandiMiKontrolEt");

        if (qm.sorgulananKisiSayisi >= 3)
        {
            if (qm.görünmezKüp != null)
                qm.görünmezKüp.SetActive(true);

            if (qm.fabrikaAdamiObjesi != null)
                qm.fabrikaAdamiObjesi.SetActive(true);

            if (qm.gorevText != null)
            {
                qm.gorevText.color = new Color(1f, 0.3f, 0.3f);
                qm.gorevText.text = "FÝNAL GÖREVÝ: (Ýpucu : Bilgisayardan DNA orneklerini inceleyebilirsin.)\n- KATÝL KÝM?";
            }
        }
    }

    private void InvokePrivateMethod(object target, string methodName)
    {
        MethodInfo method = target.GetType().GetMethod(
            methodName,
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public
        );

        if (method != null)
        {
            method.Invoke(target, null);
        }
    }

    private void SinematikObjeleriniKapat()
    {
        if (continueSirasindaKapanacakObjeler == null)
            return;

        foreach (GameObject obj in continueSirasindaKapanacakObjeler)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }
    }

    public static bool SaveExists()
    {
        return File.Exists(SavePath);
    }

    public static void DeleteSave()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
            Debug.Log("SAVE SILINDI.");
        }
    }
}