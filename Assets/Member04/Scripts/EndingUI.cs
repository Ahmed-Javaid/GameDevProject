using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EndingUI : MonoBehaviour
{
    public Button MenuBtn;
    public bool LevelDone;
    void Start()
    {
        Time.timeScale = 1f;
        LevelDone = PlayerPrefs.GetInt("Level4Done", 0) == 1;
        MenuBtn.interactable = Application.CanStreamedLevelBeLoaded("MainMenu");
    }
    public void Replay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level4");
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