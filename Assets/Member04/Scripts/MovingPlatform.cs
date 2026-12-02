using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MovingPlatform : MonoBehaviour
{
    public float Dist = 0.75f;
    public float Spd = 1f;

    public float Carry;

    Rigidbody2D Body;
    Vector2 StartPos;
    float Dir = 1f;


    void Awake()
    {
        Body = GetComponent<Rigidbody2D>();
        StartPos = Body.position;
    }

    void FixedUpdate()
    {
        Vector2 Pos = Body.position;
        Vector2 Next = Pos;

        Next.x += Dir * Spd * Time.fixedDeltaTime;

        if (Next.x >= StartPos.x + Dist)
        {
            Next.x = StartPos.x + Dist;
            Dir = -1f;
        }
        else if (Next.x <= StartPos.x - Dist)
        {
            Next.x = StartPos.x - Dist;
            Dir = 1f;
        }

        Carry = (Next.x - Pos.x) / Time.fixedDeltaTime;

        Body.MovePosition(Next);
    }
}