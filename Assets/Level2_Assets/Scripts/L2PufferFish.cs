using UnityEngine;

public class L2PufferFish : MonoBehaviour
{
    public float distance = 4f;      // how far it swims to the right
    public float speed = 1.5f;
    public float inflateRange = 2.5f;

    Vector3 start;
    float moveTime = 0f;
    float inflateTimer = 0f;
    float cooldown = 0f;
    bool inflated = false;
    Transform player;
    Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        start = transform.position;
        player = GameObject.FindWithTag("Player").transform;
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (inflated)
        {
            inflateTimer -= Time.deltaTime;
            if (inflateTimer <= 0)   // deflate after 2 seconds
            {
                inflated = false;
                anim.SetBool("Inflated", false);
                cooldown = 1f;
            }
            return;   // stays still while inflated
        }
        // Patrol back and forth
        moveTime += Time.deltaTime * speed;
        transform.position = start + Vector3.right * Mathf.PingPong(moveTime, distance);
        // Inflate when Pip comes close
        cooldown -= Time.deltaTime;
        if (cooldown <= 0 && Vector2.Distance(transform.position, player.position) < inflateRange)
        {
            inflated = true;
            inflateTimer = 2f;
            anim.SetBool("Inflated", true);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        bool fromAbove = other.transform.position.y > transform.position.y + 0.5f;

        if (fromAbove && !inflated)
        {
            // Stomp: defeat the fish and bounce Pip up
            other.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, 5);
            L2GameManager.Instance.AddScore(200);
            Destroy(gameObject);
        }
        else
        {
            L2GameManager.Instance.Damage();   // side hit, or touching it while inflated
        }
    }

}
