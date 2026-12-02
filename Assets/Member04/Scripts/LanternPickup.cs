using UnityEngine;

public class LanternPickup : MonoBehaviour
{
    public LevelFinish Finish;
    bool Taken;
    void OnTriggerEnter2D(Collider2D Other)
    {
        if (Taken)
        {
            return;
        }
        PipLife Pip = Other.GetComponent<PipLife>();
        if (Pip == null || Pip.Over)
        {
            return;
        }
        Taken = true;
        Finish.Finish();
        gameObject.SetActive(false);
    }
}