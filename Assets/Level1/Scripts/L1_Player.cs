using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class L1_Player : MonoBehaviour
{
   
    public Rigidbody2D rb;
    public float horizontal;
    public float movespeed;
    public float jumpforce;
    public bool jump=false;
    public bool isjumping=false;
    Transform scale;
    public Animator animator;
    public PlayerInput playerInput;
    public int Heart;
    private Vector3 startPosition;
    public int Life;
    public GameObject KillArea;
    public GameObject checkpoint;
    public int coin;
    public int star_coin;
    public GameObject pause;
    public GameObject resume;
    public GameObject gameover;
    public GameObject victory;
    public GameObject Endlantern;
    public Text lifeHUD;
    public Text coinHUD;
    public Text starCoinHUD;
    public GameObject heart1;
    public GameObject heart2;
    public GameObject heart3;
    public GameObject star_block;
    public GameObject star_coinHidden;
    public bool blockJumped;
    public AudioSource jump_sound;
    public AudioSource coin_sound;
    public AudioSource stomp_block_sound;
    public AudioSource drown_sound;
    public AudioSource collision_sound;
    public int score;
    public Text scoreHUD;
    public GameObject sprout_block;
    public GameObject sprout_Hidden;
    public bool sprout_blockjumped;
    public bool big;
    public float stomp_height=0.3f;
    public GameObject sprout_HUD;
    public GameObject coin_block;
    public GameObject coin_Hidden;
    public bool coin_blockjumped;
    // Start is called once before the firsumest execution of Update after the MonoBehaviour is created
    void Start()
    {
       Heart=3;
       Life=3;
       coin=0;
       star_coin=0;
       startPosition=transform.position;
       sprout_blockjumped=false;
       blockJumped=false;
       big=false;
         coin_blockjumped=false;
    }

   
    void Update()
    {

        if(playerInput.actions.FindAction("Jump").WasReleasedThisFrame() && rb.linearVelocity.y>0)
        {
            rb.linearVelocity=new Vector2(rb.linearVelocity.x,rb.linearVelocity.y*0.5f);
        }
        lifeHUD.text="x "+Life;
        coinHUD.text="x "+coin;
        starCoinHUD.text=star_coin+"/3";
        if(Heart == 3)
        {
           heart3.SetActive(true);
           heart2.SetActive(true);
           heart1.SetActive(true);
        }
        else if(Heart == 2)
        {
          
           heart2.SetActive(true);
           heart3.SetActive(false);
           heart1.SetActive(true);
        }
        else if(Heart == 1)
        {
           heart1.SetActive(true);
           heart2.SetActive(false);
           heart3.SetActive(false);
        }
        score=(coin*50)+(star_coin*150);
        scoreHUD.text="Score: "+score;
        if(big==true)
        {
              sprout_HUD.SetActive(true);
          }
          else
          {
                sprout_HUD.SetActive(false);
        }

    }
    public void goToPause(){
        
        Time.timeScale=0;
        pause.SetActive(true);
        resume.SetActive(false);
    }
    public void goToResume(){
        Time.timeScale=1;
        pause.SetActive(false);
        resume.SetActive(true);
    }
    public void goToRestart(){
        Time.timeScale=1;
        SceneManager.LoadScene("Level1");
    }
     public void goToMainMenu(){
        Time.timeScale=1;
        SceneManager.LoadScene("MainMenu");
    }
    public void goToLevel2(){
        Time.timeScale=1;
        SceneManager.LoadScene("Level2");
    }
    public void respown()
    {
        transform.position=startPosition;
        Heart=3;
        rb.linearVelocity=new Vector2(0,0);
         if(big==true)
                {
                    big=false;
                    scale=rb.transform;
                    stomp_height=0.3f;
                    scale.localScale=new Vector3(scale.localScale.x/1.5f,scale.localScale.y/1.5f,1);
                    rb.transform.localScale=scale.localScale;
                }
    }
    public void OnMove(InputValue v)
    {
        Vector2 input=v.Get<Vector2>();   
        horizontal=input.x;                   
    }
    public void OnJump(InputValue v)
    {
         if(isjumping==false)                     
         {
            jump_sound.Play();
           jump=true;              
           animator.SetTrigger("Jump");
         }
         
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {

       if(collision.gameObject==KillArea)
       {
         drown_sound.Play();
         LifeLost();
       }
       if(collision.gameObject==checkpoint)
       {
          startPosition=transform.position;
          
       }
       if(collision.name.StartsWith("Coin"))
       {
          coin_sound.Play();
          coin=coin+1;
          Destroy(collision.gameObject);
       }
       if(collision.name.StartsWith("StarCoin"))
       {
            coin_sound.Play();
          star_coin=star_coin+1;
          Destroy(collision.gameObject);
       }
        if(collision.gameObject==Endlantern)
         {
            if(star_coin>=3)
            {
               Time.timeScale=0;
               victory.SetActive(true);
               gameover.SetActive(false);
               PlayerPrefs.SetInt("Level1Done",1);
               PlayerPrefs.Save();
            }
            else
            {
               Time.timeScale=0;
               gameover.SetActive(true);
               victory.SetActive(false);
            }
            
         }
         if(collision.gameObject==sprout_Hidden)
         {
            big=true;
            scale=rb.transform;
            scale.localScale=new Vector3(scale.localScale.x * 1.5f, scale.localScale.y * 1.5f, 1);
            stomp_height=1f;
            Destroy(collision.gameObject);
         }
    }
    private void FixedUpdate()
    {
        rb.linearVelocity=new Vector2(horizontal*movespeed,rb.linearVelocity.y);
        if(jump==true)
        {
            rb.linearVelocity=new Vector2(rb.linearVelocity.x, jumpforce);
            jump=false;
        }
        if(horizontal>0 && rb.transform.localScale.x <0)
        {
            scale=rb.transform;
            scale.localScale=new Vector3(scale.transform.localScale.x *-1,scale.transform.localScale.y,1);
            rb.transform.localScale=scale.localScale;
        }
        if (horizontal<0 && rb.transform.localScale.x>0)
        {
            scale=rb.transform;
            scale.localScale=new Vector3(scale.transform.localScale.x * -1, scale.transform.localScale.y, 1);
            rb.transform.localScale=scale.localScale;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.tag=="Ground")
        {
            isjumping=false;
        }
        if(collision.gameObject.tag=="Enemy")
        {
           
            if(this.transform.position.y>collision.transform.position.y+stomp_height)
            {
                stomp_block_sound.Play();
                Destroy(collision.gameObject);
                rb.linearVelocity=new Vector2(rb.linearVelocity.x,jumpforce);
            }
            else
            {
                collision_sound.Play();
              
                if(big==true)
                {
                    big=false;
                    scale=rb.transform;
                    stomp_height=0.3f;
                    scale.localScale=new Vector3(scale.localScale.x/1.5f,scale.localScale.y/1.5f,1);
                    rb.transform.localScale=scale.localScale;
                }
                else
                {
                      Heart=Heart-1;
                if(Heart<=0)
                {
                    LifeLost();
                }
                }
            }
        }
        if(collision.gameObject==star_block && blockJumped==false)
        {
            if(this.transform.position.y<collision.transform.position.y-0.2)
            {
                stomp_block_sound.Play();   
               star_coinHidden.SetActive(true);
               blockJumped=true;
            }
           
        }
        if(collision.gameObject==sprout_block && sprout_blockjumped==false)
        {
            if(this.transform.position.y<collision.transform.position.y-0.2)
            {
                 stomp_block_sound.Play();   
               sprout_Hidden.SetActive(true);
               sprout_blockjumped=true;
            }
           
        }
        if(collision.gameObject==coin_block && coin_blockjumped==false)
        {
            if(this.transform.position.y<collision.transform.position.y-0.2)
            {
                stomp_block_sound.Play();   
                coin_Hidden.SetActive(true);
                coin_blockjumped=true;
            }
           
        }
        if(collision.gameObject.name.StartsWith("metalBrick") && big==true)
        {
            if(this.transform.position.y<collision.transform.position.y-0.2)
            {
                 stomp_block_sound.Play();   
               Destroy(collision.gameObject);
            }
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.tag=="Ground")
        {
            animator.SetTrigger("Jump");
            isjumping=true;
        }
    }
    public void LifeLost()
    {
        Life=Life-1;
        if(Life>0)
        {
            respown();
        }
        else
        {
            Time.timeScale=0;
            Debug.Log("Game Over");
            gameover.SetActive(true);
        }
    }
}
