using UnityEngine;
using UnityEngine.UI;

public class MagmaKing : MonoBehaviour
{
    public PipLife Pip;
    public GameObject Ball;
    public GameObject Wave;
    public Transform Shots;
    public Transform Art;
    public GameObject Lantern;
    public GameObject Hud;
    public Slider Bar;
    public int Hp = 3;
    SpriteRenderer Look;
    Color BaseCol;
    int State;
    float Timer;
    bool Active;
    bool Dead;
    bool HitThisStun;

    void Start()
    {
        Look = Art.GetComponent<SpriteRenderer>();
        BaseCol = Look.color;
        Hp = 3;
        Bar.value = Hp;
        Hud.SetActive(false);
        Lantern.SetActive(false);
    }
    void Update()
    {
        if (Dead || Pip.Over || Time.timeScale == 0f)
        {
            return;
        }

        if (!Active)
        {
            if (Pip.transform.position.y >= 25.4f && Mathf.Abs(Pip.transform.position.x) < 5.5f)
            {
                Active = true;
                State = 0;
                Timer = 1.5f;
                Hud.SetActive(true);
            }
            return;
        }

        if (Pip.transform.position.y < 23.8f)
        {
            ResetFight();
            return;
        }
        Timer -= Time.deltaTime;
        if (State == 0)
        {
            if (Timer <= 0f)
            {
                Shoot();
                State = 1;
                Timer = 0.6f;
                Look.color = Color.yellow;
            }
        }
        else if (State == 1)
        {
            float Part = Mathf.Clamp01(1f - Timer / 0.6f);
            float Y = Mathf.Sin(Part * Mathf.PI) * 0.8f;
            Art.localPosition = new Vector3(0f, Y, 0f);
            if (Timer <= 0f)
            {
                Art.localPosition = Vector3.zero;

                SendWave(-1f);
                SendWave(1f);

                State = 2;
                Timer = 2f;
                HitThisStun = false;

                Look.color = Color.cyan;
            }
        }
        else if (State == 2)
        {
            if (Timer <= 0f)
            {
                State = 0;
                Timer = 1.5f;
                Look.color = BaseCol;
            }
        }
    }
    void Shoot()
    {
        float Dir = 1f;
        if (Pip.transform.position.x < transform.position.x)
        {
            Dir = -1f;
        }
        Vector3 Pos = transform.position;
        Pos.x += Dir * 1.15f;
        Pos.y += 0.4f;
        GameObject Shot = Instantiate(Ball, Pos, Quaternion.identity, Shots);
        Rigidbody2D Body = Shot.GetComponent<Rigidbody2D>();
        Physics2D.IgnoreCollision(Shot.GetComponent<Collider2D>(), GetComponent<Collider2D>());
        float FlyTime = 1f;
        float Grav = Physics2D.gravity.y * Body.gravityScale;
        Vector2 Gap = (Vector2)Pip.transform.position - Body.position;
        float X = Gap.x / FlyTime;
        float Y = (Gap.y - 0.5f * Grav * FlyTime * FlyTime) / FlyTime;
        Body.linearVelocity = new Vector2(X, Y);
    }
    void SendWave(float Dir)
    {
        Vector3 Pos = transform.position;
        Pos.x += Dir * 1.1f;
        Pos.y = 25.2f;
        GameObject Shot = Instantiate(Wave, Pos, Quaternion.identity, Shots);
        Shot.GetComponent<ShockWave>().Dir = Dir;
    }

    void OnCollisionEnter2D(Collision2D Other)
    {
        Touch(Other, true);
    }
    void OnCollisionStay2D(Collision2D Other)
    {
        Touch(Other, false);
    }
    void Touch(Collision2D Other, bool NewTouch)
    {
        if (Dead || !Active || Pip.Over)
        {
            return;
        }
        PipLife Life = Other.gameObject.GetComponent<PipLife>();
        if (Life == null)
        {
            return;
        }
        bool Top = false;
        for (int i = 0; i < Other.contactCount; i++)
        {
            if (Other.GetContact(i).normal.y < -0.5f)
            {
                Top = true;
                break;
            }
        }
        if (Top && State == 2)
        {
            if (NewTouch && !HitThisStun)
            {
                HitThisStun = true;
                Hp--;
                Bar.value = Hp;
                Rigidbody2D Body = Other.gameObject.GetComponent<Rigidbody2D>();
                Body.linearVelocity = new Vector2(Body.linearVelocity.x, 10f);
                if (Hp <= 0)
                {
                    Defeat();
                }
            }
            return;
        }
        Life.FireHit();
    }
    void ClearShots()
    {
        for (int i = Shots.childCount - 1; i >= 0; i--)
        {
            Destroy(Shots.GetChild(i).gameObject);
        }
    }
    void ResetFight()
    {
        Active = false;
        State = 0;
        Hp = 3;
        HitThisStun = false;
        Bar.value = Hp;
        Hud.SetActive(false);
        Art.localPosition = Vector3.zero;
        Look.color = BaseCol;
        ClearShots();
    }
    void Defeat()
    {
        Dead = true;
        Hp = 0;
        Bar.value = 0;
        Hud.SetActive(false);
        GetComponent<Collider2D>().enabled = false;
        Art.gameObject.SetActive(false);
        ClearShots();
        Lantern.SetActive(true);
    }
}