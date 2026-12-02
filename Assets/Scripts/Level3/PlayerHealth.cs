using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxhearts = 3;
    public int hearts;
    public int lives = 3;
    public float I_frames = 1.5f; // Invinsibility Frames after taking damage
    public float I_timer; // Time of invisibility 

    public ScreenManager screens;
    public static AudioManager Instance;

    public SpriteRenderer sprite; // to make sprite blink to show Invinsibility
    public Vector3 RespawnPoint;
    private Rigidbody2D rb; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        hearts = maxhearts;
        RespawnPoint = transform.position;
    }

    // Update is called once per frame
    void Update()
    {

        if (I_timer > 0)
        {
            I_timer -= Time.deltaTime;


            if (Mathf.Ceil(I_timer * 10) % 2 == 0)
            { // wasn't working becayse I_timer is a decimel number like 1.46 so %2 was rarely true. x 10 the value fixes it -> 1.46 % 2 becomes 15 % 2     
                sprite.enabled = false;
            }

            else
                sprite.enabled = true;

        }

        else
            sprite.enabled = true;


        //for testing 
        if (Input.GetKeyDown(KeyCode.H))
        {
            takeDamage();
        }


    }



    public void takeDamage()
    {
        if(I_timer > 0)
        {
            return;
        }

        hearts--;
        AudioManager.Instance.Play(AudioManager.Instance.hurt);


        if (hearts <= 0)
        {
            LoseLife();
        }
        else {
            I_timer = I_frames;
        }


    }

    public void respawn() { 
        rb.position = RespawnPoint;

        // kept flying down because velocity was kept after respawn so it needs to be set zero
        rb.linearVelocity = Vector2.zero;
    }

    public void FellOff()
    {
        hearts--;
        AudioManager.Instance.Play(AudioManager.Instance.hurt);

        if (hearts <= 0)
        {
            LoseLife();
            
        }

        else if(hearts > 0)
        {
            respawn();
            I_timer = I_frames;
        }

    }


    public void LoseLife()
    {
        lives--;
        if (lives <= 0)
        {
            screens.ShowGameOver();
            Debug.Log("Gameover!");
            return;
        }

        hearts = maxhearts;
        respawn();
        I_timer = I_frames;
    }
}
