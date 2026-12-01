using UnityEngine; 

public class Beacon : MonoBehaviour
{
    public Level3Manager manager;
    public bool playerinRange;
    public SpriteRenderer beacon;
    public bool isLit;

    public GameObject prompt; // "Press E to enable/disable"

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        prompt.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0) { return; }

        if (playerinRange == true)
        {
            prompt.SetActive(true);
        }

        if(playerinRange == true)
        {
            if (Input.GetKeyUp(KeyCode.E))
            {
                if(isLit == true)
                {
                    isLit = false; // turn beacon off

                    beacon.color = Color.white;
                    manager.BeaconUnlit();
                }

                else if (isLit == false)
                {
                    isLit = true; // turn beacon on;
                    beacon.color = Color.yellow;
                    manager.BeaconLit();

                }
            }
        }
    }
        

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            playerinRange = true;
        }
            
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            playerinRange = false;
            prompt.SetActive(false);
        }
    }
}
