using UnityEngine;

public class LavaRise : MonoBehaviour
{
    public float Spd = 0.45f;
    public float MaxTop = 23.5f;
    public float Wait;
    float Half;
    float StartY;
    float SavedY;
    void Awake()
    {
        Half = GetComponent<BoxCollider2D>().bounds.extents.y;
        StartY = transform.position.y;
        SavedY = StartY;
    }
    void FixedUpdate()
    {
        if (Wait > 0f)
        {
            Wait = Mathf.Max(0f, Wait - Time.fixedDeltaTime);
            return;
        }
        Vector3 Pos = transform.position;
        Pos.y += Spd * Time.fixedDeltaTime;
        Pos.y = Mathf.Min(Pos.y, MaxTop - Half);
        transform.position = Pos;
    }
    public void SavePoint(float Top)
    {
        SavedY = Top - Half;
        Wait = 3f;
    }
    public void ResetLava()
    {
        Vector3 Pos = transform.position;
        Pos.y = SavedY;
        transform.position = Pos;
        Wait = 0f;
    }
    void OnTriggerEnter2D(Collider2D Other)
    {
        PipLife Pip = Other.GetComponent<PipLife>();
        if (Pip != null)
        {
            Pip.LoseLife();
        }
    }
}