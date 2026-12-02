using UnityEngine;

public class L2Pickup : MonoBehaviour
{
    public enum Type { Coin, Pearl, Helmet, Checkpoint, Lantern }
    public Type type;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (type == Type.Coin) L2GameManager.Instance.AddCoin();
        if (type == Type.Pearl) L2GameManager.Instance.AddPearl();
        if (type == Type.Helmet) L2GameManager.Instance.StartHelmet();
        if (type == Type.Lantern) L2GameManager.Instance.Win();

        if (type == Type.Checkpoint)
        {
            L2GameManager.Instance.SetCheckpoint(transform.position);
            return;   // checkpoint stays in the level
        }

        Destroy(gameObject);
    }

}
