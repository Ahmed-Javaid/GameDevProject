using UnityEngine;

public class ShockWave : MonoBehaviour
{
    public float Dir = 1f;
    public float Spd = 6f;
    Rigidbody2D Body;
    void Awake()
    {
        Body = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        Destroy(gameObject, 2f);
    }
    void FixedUpdate()
    {
        Vector2 Pos = Body.position;
        Pos.x += Dir * Spd * Time.fixedDeltaTime;

        Body.MovePosition(Pos);
    }
    void OnTriggerEnter2D(Collider2D Other)
    {
        PipLife Pip = Other.GetComponent<PipLife>();

        if (Pip != null)
        {
            Pip.Hit();
            Destroy(gameObject);
        }
    }
}