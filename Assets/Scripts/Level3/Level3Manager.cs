using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Level3Manager : MonoBehaviour
{

    public int beaconsLit = 0;
    public GameObject gateOpenText;
    private bool allBeaconsLit;
    private bool gateOpen;
    public GateLogic gate;
    public int score;

    public int coins;

  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        allBeaconsLit = false;
        gateOpen = false;
        gateOpenText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {


    }

    void UpdateGate()
    {
        if (beaconsLit == 3)
        {
            gateOpen = true;
            gate.Open();
            AudioManager.Instance.Play(AudioManager.Instance.gate);
        }

        else if (beaconsLit < 3)
        {
            gateOpen = false;
            gate.Close();
        }
    }
    void HideGateText()
    {
        gateOpenText.SetActive(false);
    }


    public void BeaconLit()
    {
        beaconsLit++;
        AudioManager.Instance.Play(AudioManager.Instance.beacon);
        if (beaconsLit == 3 && !allBeaconsLit)
        {
            allBeaconsLit = true;
            gateOpenText.SetActive(allBeaconsLit);
            Invoke("HideGateText", 5f); // so text isn't perma on
        }

        UpdateGate();

    }



    public void BeaconUnlit()
    {
        beaconsLit--;
        AudioManager.Instance.Play(AudioManager.Instance.beacon);
        UpdateGate();
    }

    public void IncreaseCoins()
    {
        coins++;
        score += 10;
    }

    public void AddScore(int amount)
    {
        score += amount;
    }
}
