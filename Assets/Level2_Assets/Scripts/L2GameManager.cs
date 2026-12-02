using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class L2GameManager : MonoBehaviour
{
    public static L2GameManager Instance;
    //player
    public float maxAir = 45f; // seconds of air
    public GameObject player;
    //hud
    public GameObject[] hearts;        // Heart1, Heart2, Heart3
    public TMP_Text livesText;
    public TMP_Text coinsText;
    public TMP_Text pearlsText;
    public TMP_Text scoreText;
    public Image airBar;               
    public GameObject helmetIndicator; 
    public Image helmetBar;            
    public GameObject helmetBubble;    

    //panels
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    //clam gate
    public GameObject clamClosed;      
    public GameObject clamOpen;

    //audio
    public AudioSource ambient;
    public AudioSource music;
    public AudioSource sfx;
    public AudioClip coinSound, pearlSound, hurtSound, helmetSound, winSound, loseSound;

    int health = 3;
    int lives = 3;
    int coins = 0;
    int pearls = 0;
    int score = 0;
    float air;       
    float helmetTime = 0f;  // time left on the Bubble Helmet
    float safeTime = 0f;    // no damage for a moment after a hit
    Vector3 checkpoint;
    bool gameEnded = false;

    public bool HasHelmet { 
        get { 
            return helmetTime > 0; 
        }
    }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        air = maxAir;
        checkpoint = player.transform.position;
        music.volume = VolumeSettings.Music;
        UpdateHud();
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        victoryPanel.SetActive(false);
        helmetIndicator.SetActive(false);
        helmetBubble.SetActive(false);
        clamOpen.SetActive(false);
    }

    void Update()
    {
        if (gameEnded) return;

        // Pause key (Esc by default, rebindable)
        if (Input.GetKeyDown(GameControls.Pause))
        {
            if (pausePanel.activeSelf) Resume();
            else Pause();
        }
        if (Time.timeScale == 0) return;

        safeTime -= Time.deltaTime;

        if (helmetTime > 0)
        {
            // Bubble Helmet: air does not drain
            helmetTime -= Time.deltaTime;
            helmetBar.fillAmount = helmetTime / 15f;
            if (helmetTime <= 0)
            {
                helmetIndicator.SetActive(false);
                helmetBubble.SetActive(false);
            }
        }
        else
        {
            // Air drains: empty air costs a heart
            air -= Time.deltaTime;
            if (air <= 0)
            {
                air = maxAir*0.5f;   // half air back to reach a vent
                LoseHeart();
            }
        }
        airBar.fillAmount = air / maxAir;
    }
    //Damage
    public void Damage()   //called by enemies and hazards
    {
        if (safeTime > 0 || gameEnded) return;
        LoseHeart();
    }
    void LoseHeart()
    {
        health--;
        safeTime = 1.5f;
        PlaySound(hurtSound);
        if (health <= 0)
        {
            lives--;
            if (lives <= 0)
            {
                GameOver();
            }
            else
            {
                // respawn at the checkpoint
                health = 3;
                air = maxAir;
                player.transform.position = checkpoint;
                player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            }
        }
        UpdateHud();
    }
    //Pickups
    public void AddCoin()
    {
        coins++;
        score += 10;
        PlaySound(coinSound);
        UpdateHud();
    }
    public void AddPearl()
    {
        pearls++;
        score += 500;
        PlaySound(pearlSound);
        if (pearls == 3)   // open the Clam Gate
        {
            clamClosed.SetActive(false);
            clamOpen.SetActive(true);
        }
        UpdateHud();
    }
    public void AddScore(int amount)
    {
        score += amount;
        UpdateHud();
    }
    public void StartHelmet()
    {
        helmetTime = 15f;
        air = maxAir;
        helmetIndicator.SetActive(true);
        helmetBubble.SetActive(true);
        PlaySound(helmetSound);
    }
    public void RefillAir(float amount)
    {
        air = Mathf.Min(air + amount, maxAir);
    }
    public void SetCheckpoint(Vector3 position)
    {
        checkpoint = position;
    }
    public void PlaySound(AudioClip clip)
    {
        if (clip != null)
            sfx.PlayOneShot(clip, VolumeSettings.Sfx);
    }
    void UpdateHud()
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].SetActive(i < health);   // hide lost hearts
        livesText.text = "x " + lives;
        coinsText.text = coins.ToString();
        pearlsText.text = pearls + " / 3";
        scoreText.text = "Score: " + score;
    }

    //End of level
    public void Win()
    {
        if (gameEnded) return;
        gameEnded = true;
        Time.timeScale = 0;
        GameProgress.CompleteLevel(2);
        music.Stop();
        if (ambient != null) ambient.Stop();
        PlaySound(winSound);
        victoryPanel.SetActive(true);
    }
    void GameOver()
    {
        gameEnded = true;
        Time.timeScale = 0;
        music.Stop();
        if (ambient != null) ambient.Stop();
        PlaySound(loseSound);
        gameOverPanel.SetActive(true);

    }

    //Buttons
    public void Pause() {
        if (gameEnded) return;
        pausePanel.SetActive(true); 
        Time.timeScale = 0; 
    }
    public void Resume() {
        if (gameEnded) return;
        pausePanel.SetActive(false); 
        Time.timeScale = 1; 
    }
    public void Restart() { 
        SceneFader.LoadScene(SceneManager.GetActiveScene().name); 
    }
    public void MainMenu() { 
        SceneFader.LoadScene("MainMenu"); 
    }
    public void LevelSelect() { 
        SceneFader.LoadScene("LevelSelect"); 
    }
    public void NextLevel() { 
        SceneFader.LoadScene("Level3"); 
    }
}