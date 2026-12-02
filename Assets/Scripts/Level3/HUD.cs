using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{

    public PlayerHealth health;
    public PlayerController player;
    public Level3Manager manager;
    public Image[] hearts; 
    public Sprite fullheart;
    public Sprite emptyheart;
    public TMP_Text livesText, coinsText, beaconsText, scoreText;
    public GameObject bootsUI;
    public Image bootsBar;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bootsUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < health.hearts)
            {
                hearts[i].sprite = fullheart;
            }
            else
                hearts[i].sprite = emptyheart;
        }

        livesText.text = "x" + health.lives;
        coinsText.text = "x" + manager.coins;
        beaconsText.text = manager.beaconsLit + "/3";
        scoreText.text = "SCORE: " + manager.score.ToString();

        if (player.bootsTimer > 0)
        {
            bootsUI.SetActive(true);
            bootsBar.fillAmount = player.bootsTimer / player.bootsDuration;
        }
        else
            bootsUI.SetActive(false);
           
        
    }
}
