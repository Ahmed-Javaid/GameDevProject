using UnityEngine;

public class Checkpoint : MonoBehaviour
{

    public Animator animator;
    bool flagstatus;
    public PlayerHealth respawnpoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        flagstatus = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if (flagstatus == false)
            {
                respawnpoint.RespawnPoint = transform.position;
                animator.SetTrigger("Activate");
                flagstatus = true;
                AudioManager.Instance.Play(AudioManager.Instance.checkpoint);
            }
        }
        
    }
}
