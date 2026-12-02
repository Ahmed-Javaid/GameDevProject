using UnityEngine;

public class FireBall : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 5f);
    }
    void OnTriggerEnter2D(Collider2D Other)
    {
        if (Other.isTrigger)
        {
            return;
        }
        PipLife Pip = Other.GetComponent<PipLife>();
        if (Pip != null)
        {
            Pip.FireHit();
        }
        Destroy(gameObject);
    }
}