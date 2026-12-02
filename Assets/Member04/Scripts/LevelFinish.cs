using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelFinish : MonoBehaviour
{
    public PipLife Pip;
    public PipMove Move;
    public GameObject VictoryPanel;
    public GameObject PauseBtn;
    public TMP_Text LanternText;
    public Button MenuBtn;
    public bool Won;

    void Start()
    {
        Won = false;
        VictoryPanel.SetActive(false);
        LanternText.text = "Lanterns: 3 / 4";
        MenuBtn.interactable =Application.CanStreamedLevelBeLoaded("MainMenu");
    }

    public void Finish()
    {
        if (Won || Pip.Over)
        {
            return;
        }
        Won = true;
        Move.enabled = false;
        Pip.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        LanternText.text = "Lanterns: 4 / 4";
        PauseBtn.SetActive(false);
        VictoryPanel.SetActive(true);
        Time.timeScale = 0f;
        PlayerPrefs.SetInt("Level4Done", 1);
        PlayerPrefs.Save();
    }

    public void ShowEnding()
    {
        if (!Won)
        {
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("Ending");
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