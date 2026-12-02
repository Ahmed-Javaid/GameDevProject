using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelUI : MonoBehaviour
{
    public PipLife Pip;
    public PipMove Move;
    public TMP_Text HpText;
    public TMP_Text LivesText;
    public Slider HpBar;
    public TMP_Text ShieldText;
    public Slider ShieldBar;
    public GameObject PausePanel;
    public GameObject OverPanel;
    public GameObject PauseBtn;
    public Button PauseMenuBtn;
    public Button OverMenuBtn;
    bool Paused;

    void Start()
    {
        Time.timeScale = 1f;
        PausePanel.SetActive(false);
        OverPanel.SetActive(false);
        bool HasMenu = Application.CanStreamedLevelBeLoaded("MainMenu");
        PauseMenuBtn.interactable = HasMenu;
        OverMenuBtn.interactable = HasMenu;
    }
    void Update()
    {
        HpText.text = "Health: " + Pip.Hp + " / 3";
        LivesText.text = "Lives: " + Pip.Lives;
        HpBar.value = Pip.Hp;     
        ShieldBar.value = Pip.ShieldTime;
        if (Pip.ShieldTime > 0f)
        {
            ShieldText.text = "Frost Shield: " + Pip.ShieldTime.ToString("0.0") + "s";
        }
        else
        {
            ShieldText.text = "Frost Shield: inactive";
        }
        if (Pip.Over && !OverPanel.activeSelf)
        {
            Paused = false;
            PausePanel.SetActive(false);
            OverPanel.SetActive(true);
            PauseBtn.SetActive(false);
            Time.timeScale = 0f;
        }
    }
    public void PauseGame()
    {
        if (Pip.Over || Paused)
        {
            return;
        }
        Paused = true;
        Move.enabled = false;
        PausePanel.SetActive(true);
        PauseBtn.SetActive(false);
        Time.timeScale = 0f;
    }
    public void ResumeGame()
    {
        if (Pip.Over)
        {
            return;
        }
        Paused = false;
        PausePanel.SetActive(false);
        PauseBtn.SetActive(true);
        Time.timeScale = 1f;
        Move.enabled = true;
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().path);
    }
    public void MainMenu()
    {
        if (!Application.CanStreamedLevelBeLoaded("MainMenu"))
        {
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}