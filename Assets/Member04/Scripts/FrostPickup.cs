using UnityEngine;

public class FrostPickup : MonoBehaviour
{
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
        Pip.GiveShield();
        Destroy(gameObject);
    }
}