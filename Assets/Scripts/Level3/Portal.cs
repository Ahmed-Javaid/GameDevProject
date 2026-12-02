using UnityEngine;

public class Portal : MonoBehaviour
{
    public Portal linkedPortal;
    public float cooldown = 0.3f;
    public static AudioManager Instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();

            // using a static end point would mean pip leaves either left or right of the portal
            // instead we can use the velocity of pip to get direction and add it to get new target 
            int side =1;
           if (rb.linearVelocityX < 0)
            {
                side = -1;
            }

            Vector3 target = linkedPortal.transform.position + new Vector3(side * 1.1f, 0f, 0f);

            if (Time.time >= player.lastTeleportTime + cooldown) {
                player.lastTeleportTime = Time.time;
                rb.position = target;
                AudioManager.Instance.Play(AudioManager.Instance.portal);

            }
         
        }
    }
}
