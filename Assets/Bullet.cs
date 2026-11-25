using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float movespeed = 5f;
    public Transform target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 3f);
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position =
            Vector2.MoveTowards(this.transform.position,
            target.transform.position, movespeed * Time.fixedDeltaTime);
    }
}
