using UnityEngine;

public class Level3Manager : MonoBehaviour
{

    private int beaconsLit = 0;
    public GameObject gateOpenText;
    private bool allBeaconsLit;
    private bool gateOpen;
    public GateLogic gate;

  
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
        UpdateGate();
    }
}
