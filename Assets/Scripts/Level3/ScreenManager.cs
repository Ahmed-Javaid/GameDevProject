using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenManager : MonoBehaviour
{
    public GameObject PausePanel;
    public GameObject VictoryPanel;
    public GameObject GameOverPanel;
    private bool isPaused;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PausePanel.SetActive(false);
        VictoryPanel.SetActive(false);
        GameOverPanel.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape)){

            if(GameOverPanel.activeSelf || VictoryPanel.activeSelf)
            {
                return;
            }

            if (!isPaused)
            {
                Pause();
            }

            else
                Resume();
        }
        
    }

    public void Pause()
    {
        Time.timeScale = 0; 
        PausePanel.SetActive(true);
        isPaused = true;
    }

    public void Resume()
    {
        Time.timeScale = 1;
        PausePanel.SetActive(false);
        isPaused = false;
    }

    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }

    public void ShowGameOver()
    {
        Time.timeScale = 0;
        GameOverPanel.SetActive(true);
        AudioManager.Instance.Play(AudioManager.Instance.gameOver);
    }

    public void ShowVictory()
    {
        Time.timeScale = 0;
        VictoryPanel.SetActive(true);
        AudioManager.Instance.Play(AudioManager.Instance.victory);
    }

    public void NextLevel()
    {
        Time.timeScale = 1;
        Debug.Log("Next level"); 
    }

    public void MainMenu()
    {
        Time.timeScale = 1;
        Debug.Log("MainMenu");

    }
}

