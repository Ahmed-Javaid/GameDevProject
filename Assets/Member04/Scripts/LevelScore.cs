using UnityEngine;
using TMPro;

public class LevelScore : MonoBehaviour
{
    public int Coins;
    public int Score;
    public TMP_Text CoinText;
    public TMP_Text ScoreText;
    void Start()
    {
        Coins = 0;
        Score = 0;
        Show();
    }
    public void AddCoin()
    {
        Coins++;
        Score += 100;
        Show();
    }
    void Show()
    {
        CoinText.text = "Coins: " + Coins;
        ScoreText.text = "Score: " + Score;
    }
}