using UnityEngine;

public class FlameImp : MonoBehaviour
{
    public Transform Pip;
    public GameObject Ball;
    public float Range = 10f;
    float Timer = 2f;
    bool Dead;
    void Update()
    {
        if (Dead)
        {
            return;
        }
        Timer -= Time.deltaTime;

        if (Timer <= 0f)
        {
            Timer = 2f;
            if (Vector2.Distance(transform.position, Pip.position) <= Range)
            {
                Shoot();
            }
        }
    }
    void Shoot()
    {
        float Dir = 1f;
        if (Pip.position.x < transform.position.x)
        {
            Dir = -1f;
        }
        Vector3 Pos = transform.position;
        Pos.x += Dir * 0.7f;
        Pos.y += 0.45f;
        GameObject Shot = Instantiate(Ball, Pos, Quaternion.identity);
        Rigidbody2D Body = Shot.GetComponent<Rigidbody2D>();
        Physics2D.IgnoreCollision(Shot.GetComponent<Collider2D>(),GetComponent<Collider2D>());
        float FlyTime = 1f;
        float Grav = Physics2D.gravity.y * Body.gravityScale;
        Vector2 Gap = (Vector2)Pip.position - Body.position;
        float X = Gap.x / FlyTime;
        float Y = (Gap.y - 0.5f * Grav * FlyTime * FlyTime) / FlyTime;
        Body.linearVelocity = new Vector2(X, Y);
    }
    void OnCollisionEnter2D(Collision2D Other)
    {
        Touch(Other);
    }
    void OnCollisionStay2D(Collision2D Other)
    {
        Touch(Other);
    }
    void Touch(Collision2D Other)
    {
        if (Dead)
        {
            return;
        }
        PipLife Life = Other.gameObject.GetComponent<PipLife>();
        if (Life == null || Life.Over)
        {
            return;
        }
        bool Stomp = false;
        for (int i = 0; i < Other.contactCount; i++)
        {
            if (Other.GetContact(i).normal.y < -0.5f)
            {
                Stomp = true;
                break;
            }
        }
        if (Stomp)
        {
            Dead = true;
            Rigidbody2D Body = Other.gameObject.GetComponent<Rigidbody2D>();
            Body.linearVelocity = new Vector2(Body.linearVelocity.x, 9f);
            GetComponent<Collider2D>().enabled = false;
            Vector3 Size = transform.localScale;
            Size.y *= 0.25f;
            transform.localScale = Size;
            Destroy(gameObject, 0.15f);
        }
        else
        {     
            Life.FireHit();
        }
    }
}