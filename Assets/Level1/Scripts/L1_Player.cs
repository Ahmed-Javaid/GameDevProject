using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class L1_Player : MonoBehaviour
{
   //for movement and jump related things
    public Rigidbody2D rb;
    public float horizontal;
    public float movespeed;
    public float jumpforce;
    public bool jump=false;
    public bool isjumping=false;
    Transform scale;
    public Animator animator;
    public PlayerInput playerInput;
    //heart,life and respown related variables
    public int Heart;
    private Vector3 startPosition;
    public int Life;
    //special areas in the game
    public GameObject KillArea;
    public GameObject checkpoint;
    //coins and star coins total count variables
    public int coin;
    public int star_coin;
    //panels in the game
    public GameObject pause;
    public GameObject resume;
    public GameObject gameover;
    public GameObject victory;
    public GameObject Endlantern;
    //HUD related variables
    public Text lifeHUD;
    public Text coinHUD;
    public Text starCoinHUD;
    public GameObject heart1;
    public GameObject heart2;
    public GameObject heart3;
    //variables to implement star coins from blocks
    public GameObject star_block;
    public GameObject star_coinHidden;
    public bool blockJumped;
    //sounds 
    public AudioSource jump_sound;
    public AudioSource coin_sound;
    public AudioSource stomp_block_sound;
    public AudioSource drown_sound;
    public AudioSource collision_sound;
    public int score;
    public Text scoreHUD;
    //variables tp implement sprout logic
    public GameObject sprout_block;
    public GameObject sprout_Hidden;
    public bool sprout_blockjumped;
    public bool big;
    //how above should pip be form the enemy to stomp and destroy it
    public float stomp_height=0.3f;
    public GameObject sprout_HUD;
    //variabes to implement coin from blocks logic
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
        //Releasing the space bar early reduces the jump height and holding it long will make pip jump higher
        if(playerInput.actions.FindAction("Jump").WasReleasedThisFrame() && rb.linearVelocity.y>0)
        {
            rb.linearVelocity=new Vector2(rb.linearVelocity.x,rb.linearVelocity.y*0.5f);
        }
        //displayss the life,coin,start coin numbers on HUD
        lifeHUD.text="x "+Life;
        coinHUD.text="x "+coin;
        starCoinHUD.text=star_coin+"/3";
        //If 3 herats are left,it will display 3 hearts on left panel
        if(Heart == 3)
        {
           heart3.SetActive(true);
           heart2.SetActive(true);
           heart1.SetActive(true);
        }
        //if two herats are left,only two hearts will be displaye in the HUD
        else if(Heart == 2)
        {
          
           heart2.SetActive(true);
           heart3.SetActive(false);
           heart1.SetActive(true);
        }
        //if one heart is ledt only it will be dispalyed
        else if(Heart == 1)
        {
           heart1.SetActive(true);
           heart2.SetActive(false);
           heart3.SetActive(false);
        }
        //calculate the score collecting one coin results in 50 points and 1 star coin results in 150 ponts;
        score=(coin*50)+(star_coin*150);
        //displays the score in right HUD
        scoreHUD.text="Score: "+score;
        //sprout image is only dispalyed in the left panel when pip has collected sprout and became bigger
        if(big==true)
        {
              sprout_HUD.SetActive(true);
          }
          else
          {
                sprout_HUD.SetActive(false);
        }

    }
    //Dsplays the pause panel when pause button is pressed
    public void goToPause(){
        
        Time.timeScale=0;
        pause.SetActive(true);
        resume.SetActive(false);
    }
  //returns back to the game when resume button is pressed
    public void goToResume(){
        Time.timeScale=1;
        pause.SetActive(false);
        resume.SetActive(true);
    }
    //restarts the game when restart button is pressed
    public void goToRestart(){
        Time.timeScale=1;
        SceneManager.LoadScene("Level1");
    }
    //Dispalys the main menu
     public void goToMainMenu(){
        Time.timeScale=1;
        SceneManager.LoadScene("MainMenu");
    }
    //Displaye the level2 when go to next level button is pressed
    public void goToLevel2(){
        Time.timeScale=1;
        SceneManager.LoadScene("Level2");
    }
    //this function causes the player to return back to the start position
    public void respown()
    {
        transform.position=startPosition;
        //also a heart is lost when pip respowns 
        Heart=3;
        rb.linearVelocity=new Vector2(0,0);
        //if pip was big and he respawned,this function will cause him to return bck to original size
         if(big==true)
                {
                    big=false;
                    scale=rb.transform;
                    stomp_height=0.3f;
                    scale.localScale=new Vector3(scale.localScale.x/1.5f,scale.localScale.y/1.5f,1);
                    rb.transform.localScale=scale.localScale;
                }
    }
    //this function only gets the horizont direction including both left and right
    public void OnMove(InputValue v)
    {
        Vector2 input=v.Get<Vector2>();   
        horizontal=input.x;                   
    }
    //this funcion is called when space bar is pressed,a sound is played and pip jumps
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
      //if pip collides with the kill area,he will lose a life and a sound is also played
       if(collision.gameObject==KillArea)
       {
         drown_sound.Play();
         LifeLost();
       }
       //if pip crosses a checkpoint then the start position becomes the checkpoint itself
       if(collision.gameObject==checkpoint)
       {
          startPosition=transform.position;
          
       }
       //if pip collides with coins,the coin sound is played and coint is incremented by 1 as well as it is destroyed
       if(collision.name.StartsWith("Coin"))
       {
          coin_sound.Play();
          coin=coin+1;
          Destroy(collision.gameObject);
       }
       //ip pip collids with a strat coin the the star coin is increased by 1 and sound is played.Also the star coin is destroyed
       if(collision.name.StartsWith("StarCoin"))
       {
            coin_sound.Play();
          star_coin=star_coin+1;
          Destroy(collision.gameObject);
       }
       //ip pip collides with the end lantern and if the star coins are 3 or more the victory panel will be displayed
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
            //if star coins are less than 3 then gameover panel is displayed
            else
            {
               Time.timeScale=0;
               gameover.SetActive(true);
               victory.SetActive(false);
            }
            
         }
         //ip pip collides with sprout,then big is set to true and his size is increased by 1.5 and the sprout is deatroyed
         if(collision.gameObject==sprout_Hidden)
         {
            big=true;
            scale=rb.transform;
            scale.localScale=new Vector3(scale.localScale.x * 1.5f, scale.localScale.y * 1.5f, 1);
            stomp_height=1f;
            Destroy(collision.gameObject);
         }
    }
    //physics related changes are done in this function
    private void FixedUpdate()
    {
        //the beow line causes pip to move left and right when the a and d  are pressed
        rb.linearVelocity=new Vector2(horizontal*movespeed,rb.linearVelocity.y);
        //if space bar is pressed then pip jumps abd jump variable is set to false
        if(jump==true)
        {
            rb.linearVelocity=new Vector2(rb.linearVelocity.x, jumpforce);
            jump=false;
        }
        //if pip is movung right then turn his face toright
        if(horizontal>0 && rb.transform.localScale.x <0)
        {
            scale=rb.transform;
            scale.localScale=new Vector3(scale.transform.localScale.x *-1,scale.transform.localScale.y,1);
            rb.transform.localScale=scale.localScale;
        }
        //if pip is moving left then turn his face to left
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
        //if pip collides with Enemy and pip hits it from the above the enemy is destroyed and pip jumps up
        if(collision.gameObject.tag=="Enemy")
        {
           
            if(this.transform.position.y>collision.transform.position.y+stomp_height)
            {
                stomp_block_sound.Play();
                Destroy(collision.gameObject);
                rb.linearVelocity=new Vector2(rb.linearVelocity.x,jumpforce);
            }
            //else collision sound is played and if pip is big then he becomes small otherwise a heart is lost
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
                      //if hearts are zero or less the pip loses a life
                if(Heart<=0)
                {
                    LifeLost();
                }
                }
            }
        }
        //if pip collide with the star block and coin has not been collected then a sound will play and the hidden star coin con will be made visible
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
            //ip pip collides with the sprout block and it has not been collected then a sound will play and the hidden sprout will be made visible
            if(this.transform.position.y<collision.transform.position.y-0.2)
            {
                 stomp_block_sound.Play();   
               sprout_Hidden.SetActive(true);
               sprout_blockjumped=true;
            }
           
        }
        //if pip collide with the coin block and coin has not been collected then a sound will play and the hidden con will be made visible
        if(collision.gameObject==coin_block && coin_blockjumped==false)
        {
            if(this.transform.position.y<collision.transform.position.y-0.2)
            {
                stomp_block_sound.Play();   
                coin_Hidden.SetActive(true);
                coin_blockjumped=true;
            }
           
        }
        //if pip is bid and he collides with metal brick only then the metal brick is destroyed;Also a collision sound is played
        if(collision.gameObject.name.StartsWith("metalBrick") && big==true)
        {
            if(this.transform.position.y<collision.transform.position.y-0.2)
            {
                 stomp_block_sound.Play();   
               Destroy(collision.gameObject);
            }
        }
    }
    //if pip is not on the ground and jumping then the jumping animation is played and isjumping is set to true
    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.tag=="Ground")
        {
            animator.SetTrigger("Jump");
            isjumping=true;
        }
    }
    //this function causes the life variable to be decreaesed by 1
    public void LifeLost()
    {
        Life=Life-1;
        //if lives are not zero then pip will be respawned
        if(Life>0)
        {
            respown();
        }
        //if all lives are lost then gameover panel is displayed
        else
        {
            Time.timeScale=0;
            Debug.Log("Game Over");
            gameover.SetActive(true);
        }
    }
}
