using UnityEngine;

public class L2Current : MonoBehaviour
{
    public float push = 3f;  // + pushes right, - pushes left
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
        if (other.CompareTag("Player")) other.GetComponent<L2Player>().pushX = push;
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) other.GetComponent<L2Player>().pushX = 0;
    }
}
