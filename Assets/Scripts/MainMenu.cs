using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject creditsPanel;
    public AudioSource musicSource;    // menu music
    public AudioSource sfxSource;      // button clicks
    public AudioClip clickSound;

    void Start()
    {
        // Menu music uses the saved volume from Settings
        musicSource.volume = VolumeSettings.Music;
    }

    void Click()
    {
        if (clickSound != null) sfxSource.PlayOneShot(clickSound, VolumeSettings.Sfx);
    }

    public void StartGame()
    {
        Click();
        SceneFader.LoadScene("LevelSelect");
    }

    public void OpenSettings()
    {
        Click();
        settingsPanel.SetActive(true);
    }

    public void OpenCredits()
    {
        Click();
        creditsPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Click();
        Application.Quit();          // only works in the built game
        Debug.Log("Quit pressed");  // shows in the Console in the editor
    }
}