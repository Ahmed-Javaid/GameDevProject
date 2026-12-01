using UnityEngine;

// Gently bobs an object up and down (used for the title-screen islands)
public class MenuFloat : MonoBehaviour
{
    public float height = 0.25f;   // how far it moves
    public float speed = 1f;       // how fast
    public float offset = 0f;      // so islands don't move in sync

    Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * speed + offset) * height;
        transform.localPosition = startPos + new Vector3(0f, y, 0f);
    }
}