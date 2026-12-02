using UnityEngine;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
    public Button[] levelButtons;      // Level 1-4 buttons, in order

    public RectTransform currentRing;  // pulsing ring on the current level
    public string[] sceneNames = { "Level1", "Level2", "Level3", "Level4" };

    void Start()
    {
        int unlocked = GameProgress.UnlockedLevel();

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int level = i + 1;
            bool open = level <= unlocked;
            levelButtons[i].interactable = open;      // locked levels can't be clicked
           
        }

        // Put the ring on the newest unlocked level
        int current = Mathf.Min(unlocked, levelButtons.Length);
        currentRing.position = levelButtons[current - 1].transform.position;
    }

    public void LoadLevel(int index)          // 0 = Level 1, 1 = Level 2 ...
    {
        SceneFader.LoadScene(sceneNames[index]);
    }

    public void BackToMenu()
    {
        SceneFader.LoadScene("MainMenu");
    }

    public void ResetProgress()               // for testing
    {
        PlayerPrefs.DeleteKey("UnlockedLevel");
        for (int i = 1; i <= 4; i++) PlayerPrefs.DeleteKey("Level" + i + "Complete");
        SceneFader.LoadScene("LevelSelect");
    }
}