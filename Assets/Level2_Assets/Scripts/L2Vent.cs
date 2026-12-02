using UnityEngine;

public class L2Vent : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player")) L2GameManager.Instance.RefillAir(25f * Time.deltaTime);
    }
}
