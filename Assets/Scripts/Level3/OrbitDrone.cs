using UnityEngine;

public class OrbitDrone : MonoBehaviour
{
    public float speed = 90f;
    public float radius = 2f;
    public float angle;
    private PlayerHealth health;
    private Vector3 center;
    private Rigidbody2D rb; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        center = transform.position;
        rb = GetComponent<Rigidbody2D>();
        
    }

    private void FixedUpdate()
    {
        angle += speed * Time.fixedDeltaTime;
        float rad = angle * Mathf.Deg2Rad; // cos and sin functions need rad not degrees
        Vector3 Targer = center + new Vector3(Mathf.Cos(rad) * radius, Mathf.Sin(rad) * radius, 0);
        rb.MovePosition(Targer);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // helper function I sought out to see circular path of drone in scene 
    private void OnDrawGizmos()
    {
        if (Application.isPlaying) { 
            Gizmos.DrawWireSphere(center, radius);
        }
        else
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            // if pip is higher than the drone and collides then its a stomp and thus kills the drone
            if (collision.gameObject.transform.position.y > transform.position.y + 0.6f)
            {
                PlayerController pc = collision.gameObject.GetComponent<PlayerController>();
                pc.Bounce(10f);
                pc.LM.AddScore(100);

                Destroy(gameObject);
                AudioManager.Instance.Play(AudioManager.Instance.stomp);
            }

            else
            {
                health = collision.gameObject.GetComponent<PlayerHealth>();
                health.takeDamage();
            }
        }
        
        
    }
}
