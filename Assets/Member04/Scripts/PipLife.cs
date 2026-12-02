using UnityEngine;

public class PipLife : MonoBehaviour
{
    public int Hp = 3;
    public int Lives = 3;
    public LavaRise Lava;
    public bool Over;
    public float ShieldTime;
    public GameObject ShieldView;
    Rigidbody2D Body;
    PipMove Move;
    Vector2 Spawn;
    float HurtTime;
    float DeathTime;

    void Awake()
    {
        Time.timeScale = 1f;
        Body = GetComponent<Rigidbody2D>();
        Move = GetComponent<PipMove>();
        Spawn = transform.position;
        Hp = 3;
        Lives = 3;
        Over = false;
        ShieldTime = 0f;
        if (ShieldView != null)
        {
            ShieldView.SetActive(false);
        }
    }
    void Update()
    {
        if (Over)
        {
            return;
        }
        if (HurtTime > 0f)
        {
            HurtTime -= Time.deltaTime;
        }
        if (DeathTime > 0f)
        {
            DeathTime -= Time.deltaTime;
        }
        if (ShieldTime > 0f)
        {
            ShieldTime = Mathf.Max(0f, ShieldTime - Time.deltaTime);
        }
        if (ShieldView != null)
        {
            ShieldView.SetActive(ShieldTime > 0f);
        }
        if (transform.position.y < -8f)
        {
            LoseLife();
        }
    }
    public void GiveShield()
    {
        if (Over)
        {
            return;
        }
        ShieldTime = 8f;
        if (ShieldView != null)
        {
            ShieldView.SetActive(true);
        }
    }

    public void FireHit()
    {
        if (ShieldTime > 0f)
        {
            return;
        }
        Hit();
    }

    public void Hit()
    {
        if (Over || HurtTime > 0f || DeathTime > 0f)
        {
            return;
        }
        Hp--;
        HurtTime = 1f;
        if (Hp <= 0)
        {
            LoseLife();
        }
    }

    public void SetSpawn(Vector2 Pos)
    {
        Spawn = Pos;
    }

    public void LoseLife()
    {
        if (Over || DeathTime > 0f)
        {
            return;
        }
        DeathTime = 0.2f;
        Lives--;
        ShieldTime = 0f;
        if (ShieldView != null)
        {
            ShieldView.SetActive(false);
        }
        if (Lives <= 0)
        {
            Lives = 0;
            Hp = 0;
            Over = true;
            Body.linearVelocity = Vector2.zero;
            Move.enabled = false;
            Body.simulated = false;
            Time.timeScale = 0f;
            Debug.Log("Game Over");
            return;
        }

        Hp = 3;
        HurtTime = 1f;
        Body.linearVelocity = Vector2.zero;
        Body.position = Spawn;
        Lava.ResetLava();
    }
}