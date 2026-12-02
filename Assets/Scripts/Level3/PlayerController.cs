using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float movespeed;

    public Level3Manager LM;
    private Rigidbody2D RB;
    private bool isGrounded;
    private bool isJumping;
    public float jumpforce = 12;
    public float lastTeleportTime = -10f;

    private bool jumpcut;
    public float jumpCutMultiplier = 0.5f; // how much of the upward speed is kept when you release Space

    private float moveInput;

    //Moonboots Variables
    public float bootsDuration = 10;
    public float bootsTimer;
    public float bootsJumpMultiplier = 1.22f;
    public float bootsFallMultiplier = 0.5f;
    public float normalGravity;

    private GameObject bootsPickup;

    public SpriteRenderer visual;
    public Sprite normalSprite;
    public Sprite bootsSprite; 






    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RB = GetComponent<Rigidbody2D>(); // its going to be attached to pip so getting it directly, rather drag and drop
        normalGravity = RB.gravityScale;
    }

    private void FixedUpdate()
    {
        RB.linearVelocity = new Vector2(moveInput * movespeed, RB.linearVelocity.y);

        //moonboots
        if (bootsTimer > 0)
        {
            if (isJumping == true)
            {
                RB.linearVelocity = new Vector2(RB.linearVelocity.x, jumpforce * bootsJumpMultiplier);
                isJumping = false;
                AudioManager.Instance.Play(AudioManager.Instance.jump);
            }

            if (bootsTimer > 0 && RB.linearVelocityY < 0) // if pip is falling
            {
                RB.gravityScale = normalGravity * bootsFallMultiplier;
            }

            else
                RB.gravityScale = normalGravity;


        }
        else
            RB.gravityScale = normalGravity;

        if (isJumping == true)
        {
            RB.linearVelocity = new Vector2(RB.linearVelocity.x, jumpforce);
            AudioManager.Instance.Play(AudioManager.Instance.jump);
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

        // for moonboots
        if (bootsTimer > 0)
        {
            bootsTimer -= Time.deltaTime;
            visual.sprite = bootsSprite;

        }
        else
            visual.sprite = normalSprite;
    }

 

    void ActivateMoonBoots()
    {
        bootsTimer = bootsDuration;   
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

    void RespawnBoots()
    {
        bootsPickup.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Moonboots")
        {
            ActivateMoonBoots();
            AudioManager.Instance.Play(AudioManager.Instance.bootsOn);
            bootsPickup = collision.gameObject;
            bootsPickup.SetActive(false);
            Invoke("RespawnBoots", 10f);

        }


        if(collision.gameObject.tag == "Coin"){
            LM.IncreaseCoins();
            AudioManager.Instance.Play(AudioManager.Instance.coin);
            Destroy(collision.gameObject);

        }
    }
}
