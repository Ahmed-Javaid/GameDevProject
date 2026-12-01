using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float movespeed;
    private Rigidbody2D RB;
    private bool isGrounded;
    private bool isJumping;
    public float jumpforce = 12;
    public float lastTeleportTime = -10f;

    private bool jumpcut;
    public float jumpCutMultiplier = 0.5f; // how much of the upward speed is kept when you release Space

    private float moveInput;




    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RB = GetComponent<Rigidbody2D>(); // its going to be attached to pip so getting it directly, rather drag and drop
    }

    private void FixedUpdate()
    {
        RB.linearVelocity = new Vector2(moveInput * movespeed, RB.linearVelocity.y);

        if (isJumping == true)
        {
            RB.linearVelocity = new Vector2(RB.linearVelocity.x, jumpforce);
            isJumping = false;
        }

        if (jumpcut == true && RB.linearVelocity.y > 0) 
        { 
            RB.linearVelocity = new Vector2(RB.linearVelocity.x, RB.linearVelocity.y * jumpCutMultiplier);
        }

        jumpcut = false;

        if (moveInput > 0 && RB.transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, 1);
        }
        if (moveInput < 0 && RB.transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, 1);
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0) { return; }

        moveInput = Input.GetAxisRaw("Horizontal"); // returns -1 or 1 for A/D

        if (Input.GetKeyUp(KeyCode.Space)) // for variable height
        {
            jumpcut = true;

        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if(isGrounded)
            {
                isJumping = true;
            }
   
        }
    }

    public void Bounce(float force)
    {
        RB.linearVelocityY = force;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Ground")
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGrounded = false;
        }
    }
}
