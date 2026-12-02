using UnityEngine;

public class L2Player : MonoBehaviour
{
    public float speed = 4f;          // left/right speed
    public float strokePower = 5f;    // upward push per swim stroke
    public float maxSinkSpeed = 1.5f; // slow sinking
    public AudioClip strokeSound;

    [HideInInspector] public float pushX;   // set by water currents

    Rigidbody2D rb;
    SpriteRenderer sr;
    Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Time.timeScale == 0) return;   // paused or game over

        float boost = 1f;
        if (L2GameManager.Instance.HasHelmet) boost = 1.5f;   // Bubble Helmet: 1.5x faster

        float x = 0;
        if (Input.GetKey(GameControls.Left)) x = -1;
        if (Input.GetKey(GameControls.Right)) x = 1;

        Vector2 v = rb.linearVelocity;
        v.x = x * speed * boost + pushX;   // current pushes sideways

        if (Input.GetKeyDown(GameControls.Jump))   // one swim stroke up
        {
            v.y = strokePower * boost;
            anim.SetTrigger("Stroke");
            L2GameManager.Instance.PlaySound(strokeSound);
        }

        if (v.y < -maxSinkSpeed) v.y = -maxSinkSpeed;   // sink slowly
        rb.linearVelocity = v;

        if (x != 0) sr.flipX = x < 0;      // face the swim direction
        anim.SetBool("Moving", x != 0);
    }
}