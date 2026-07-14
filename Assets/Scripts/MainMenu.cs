using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Button continueButton;
    public Button multiplayerButton;

    public GameObject mainPanel;
    public GameObject optionsPanel;

    public OptionsMenu optionsMenuScript;

    private void Start()
    {
        continueButton.interactable = false;
        multiplayerButton.interactable = false;

        if (SaveSystem.SaveExists())
        {
            continueButton.interactable = true;
        }

        optionsPanel.SetActive(false);
    }

    public void NewGame()
    {
        SaveSystem.DeleteSave();

        SceneManager.LoadScene("Oyun");
    }

    public void ContinueGame()
    {
        SceneManager.LoadScene("Oyun");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenOptions()
    {
        mainPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        // Artýk ApplySettings aramamýza gerek yok çünkü yeni sistem anýnda kaydediyor!
        optionsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }
}