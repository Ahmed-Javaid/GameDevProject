using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    public LevelScore Stats;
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
        Stats.AddCoin();
        Destroy(gameObject);
    }
}