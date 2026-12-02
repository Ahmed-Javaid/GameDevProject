using UnityEngine;
using TMPro;

public class StoryUI : MonoBehaviour
{
    public GameObject Panel;
    public TMP_Text Text;
    public PipLife Pip;
    public LevelFinish Finish;
    float Timer;
    void Start()
    {
        Show("Pip has reached the Magma Fortress. " + "Climb to the throne room and recover the final Star Lantern!",8f);
    }
    void Update()
    {
        if (Pip.Over || Finish.Won)
        {
            Panel.SetActive(false);
            return;
        }
        if (Timer > 0f)
        {
            Timer -= Time.deltaTime;
            if (Timer <= 0f)
            {
                Panel.SetActive(false);
            }
        }
    }
    public void Show(string Message, float Seconds)
    {
        if (Pip.Over || Finish.Won)
        {
            return;
        }
        Text.text = Message;
        Timer = Seconds;
        Panel.SetActive(true);
    }
}